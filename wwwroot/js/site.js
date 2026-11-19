// PhoneStore - Modern Client-side Logic

// Toast Notification Helper
function showCartToast(title, message, isSuccess) {
    if (typeof isSuccess === 'undefined') isSuccess = true;
    const toastEl = document.getElementById('cartToast');
    if (!toastEl) return;

    const toastTitle = document.getElementById('toastTitle');
    const toastMessage = document.getElementById('toastMessage');
    if (toastTitle) toastTitle.textContent = title;
    if (toastMessage) toastMessage.textContent = message;

    if (window.bootstrap && window.bootstrap.Toast) {
        const toast = bootstrap.Toast.getOrCreateInstance(toastEl, { delay: 4000 });
        toast.show();
    } else {
        alert(message);
    }
}

// Update all cart count badges in the page (desktop & mobile bottom nav)
function updateCartBadges(count) {
    const badges = document.querySelectorAll('.cart-badge-count');
    badges.forEach(badge => {
        if (count > 0) {
            badge.textContent = count;
            badge.style.display = 'inline-block';
        } else {
            badge.style.display = 'none';
        }
    });
}

// Global AJAX Add to Cart function
function addToCartAjax(productId, quantity, buttonElement, redirectToCheckout) {
    if (!productId) return;
    quantity = quantity || 1;
    redirectToCheckout = !!redirectToCheckout;

    let originalHtml = '';
    if (buttonElement) {
        originalHtml = buttonElement.innerHTML;
        buttonElement.disabled = true;
        buttonElement.innerHTML = '<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span>';
    }

    const formData = new FormData();
    formData.append('productId', productId);
    formData.append('quantity', quantity);

    const tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
    if (tokenInput) {
        formData.append('__RequestVerificationToken', tokenInput.value);
    }

    fetch('/Cart/AddToCart', {
        method: 'POST',
        body: formData,
        headers: {
            'X-Requested-With': 'XMLHttpRequest',
            'Accept': 'application/json'
        }
    })
    .then(res => res.json())
    .then(data => {
        if (buttonElement) {
            buttonElement.disabled = false;
            buttonElement.innerHTML = originalHtml;
        }

        if (data.success) {
            updateCartBadges(data.cartCount);
            if (redirectToCheckout) {
                window.location.href = '/Orders/Checkout';
            } else {
                showCartToast('Thành công!', data.productName ? `Đã thêm "${data.productName}" vào giỏ hàng!` : data.message, true);
            }
        } else {
            showCartToast('Thông báo', data.message || 'Không thể thêm sản phẩm vào giỏ hàng.', false);
        }
    })
    .catch(err => {
        console.error('Add to cart error:', err);
        if (buttonElement) {
            buttonElement.disabled = false;
            buttonElement.innerHTML = originalHtml;
        }
        showCartToast('Lỗi', 'Không thể kết nối đến máy chủ. Vui lòng thử lại!', false);
    });
}

// Intercept Add to Cart forms automatically across the application
document.addEventListener('DOMContentLoaded', function () {
    document.addEventListener('submit', function (e) {
        const form = e.target;
        const action = form ? (form.getAttribute('action') || '') : '';
        if (form && (action.indexOf('AddToCart') !== -1 || form.getAttribute('asp-action') === 'AddToCart')) {
            e.preventDefault();
            const productIdInput = form.querySelector('input[name="productId"]');
            const quantityInput = form.querySelector('input[name="quantity"]');
            const submitBtn = form.querySelector('button[type="submit"]');

            const productId = productIdInput ? parseInt(productIdInput.value) : 0;
            const quantity = quantityInput ? parseInt(quantityInput.value) : 1;

            if (productId > 0) {
                addToCartAjax(productId, quantity, submitBtn);
            }
        }
    });

    // Check cart count on page load
    fetch('/Cart/GetCartCount')
        .then(res => res.json())
        .then(data => {
            if (data && typeof data.count !== 'undefined') {
                updateCartBadges(data.count);
            }
        })
        .catch(() => {});
});
