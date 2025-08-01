document.addEventListener('DOMContentLoaded', function() {
    const wheel = document.getElementById('luckyWheel');
    const spinButton = document.getElementById('spinButton');
    const resultModal = new bootstrap.Modal(document.getElementById('resultModal'));
    const resultMessage = document.getElementById('resultMessage');
    const viewVouchersBtn = document.getElementById('viewVouchersBtn');
    
    let isSpinning = false;
    let currentRotation = 0;
    
    if (!wheel || !spinButton) return;
    
    // Lấy số lượng segment từ DOM
    const segments = wheel.querySelectorAll('.wheel-segment');
    const segmentCount = segments.length;
    const segmentAngle = 360 / segmentCount;
    
    spinButton.addEventListener('click', function() {
        if (isSpinning) return;
        
        spinWheel();
    });
    
    function spinWheel() {
        isSpinning = true;
        spinButton.disabled = true;
        spinButton.classList.add('loading');
        
        // Tính toán góc quay ngẫu nhiên
        const minSpins = 3; // Tối thiểu 3 vòng
        const maxSpins = 5; // Tối đa 5 vòng
        const spins = Math.random() * (maxSpins - minSpins) + minSpins;
        
        // Chọn segment ngẫu nhiên
        const randomSegment = Math.floor(Math.random() * segmentCount);
        const targetAngle = randomSegment * segmentAngle;
        
        // Tính tổng góc quay
        const totalRotation = spins * 360 + targetAngle;
        currentRotation += totalRotation;
        
        // Set CSS custom property cho animation
        wheel.style.setProperty('--spin-degrees', `${currentRotation}deg`);
        
        // Thêm class spinning để trigger animation
        wheel.classList.add('spinning');
        
        // Gọi API sau khi animation bắt đầu
        setTimeout(() => {
            callSpinAPI();
        }, 500);
        
        // Kết thúc animation sau 4 giây
        setTimeout(() => {
            wheel.classList.remove('spinning');
            spinButton.disabled = false;
            spinButton.classList.remove('loading');
            isSpinning = false;
            
            // Thêm hiệu ứng winner nếu trúng voucher
            if (window.lastSpinResult && window.lastSpinResult.hasVoucher) {
                wheel.classList.add('winner');
                setTimeout(() => {
                    wheel.classList.remove('winner');
                }, 1500);
            }
        }, 4000);
    }
    
    function callSpinAPI() {
        fetch('/LuckyWheel/Spin', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]')?.value || ''
            }
        })
        .then(response => response.json())
        .then(data => {
            window.lastSpinResult = data;
            
            setTimeout(() => {
                showResult(data);
            }, 3500); // Hiển thị kết quả sau khi animation gần kết thúc
        })
        .catch(error => {
            console.error('Error spinning wheel:', error);
            setTimeout(() => {
                showResult({
                    success: false,
                    message: 'Có lỗi xảy ra, vui lòng thử lại sau'
                });
            }, 3500);
        });
    }
    
    function showResult(data) {
        if (data.success) {
            resultMessage.innerHTML = `
                <div class="text-success">
                    <i class="fas fa-trophy fa-2x mb-3"></i>
                    <p class="mb-0">${data.message}</p>
                </div>
            `;
            
            if (data.hasVoucher) {
                viewVouchersBtn.style.display = 'inline-block';
            } else {
                viewVouchersBtn.style.display = 'none';
            }
        } else {
            resultMessage.innerHTML = `
                <div class="text-danger">
                    <i class="fas fa-exclamation-triangle fa-2x mb-3"></i>
                    <p class="mb-0">${data.message}</p>
                </div>
            `;
            viewVouchersBtn.style.display = 'none';
        }
        
        resultModal.show();
    }
    
    // Thêm hiệu ứng hover cho wheel
    wheel.addEventListener('mouseenter', function() {
        if (!isSpinning) {
            this.style.transform = 'scale(1.02)';
        }
    });
    
    wheel.addEventListener('mouseleave', function() {
        if (!isSpinning) {
            this.style.transform = 'scale(1)';
        }
    });
    
    // Thêm hiệu ứng click cho spin button
    spinButton.addEventListener('mousedown', function() {
        if (!isSpinning) {
            this.style.transform = 'scale(0.95)';
        }
    });
    
    spinButton.addEventListener('mouseup', function() {
        if (!isSpinning) {
            this.style.transform = 'scale(1)';
        }
    });
    
    // Thêm hiệu ứng âm thanh (tùy chọn)
    function playSpinSound() {
        // Có thể thêm âm thanh quay ở đây
        // const audio = new Audio('/sounds/spin.mp3');
        // audio.play();
    }
    
    // Thêm hiệu ứng confetti khi trúng voucher (tùy chọn)
    function showConfetti() {
        // Có thể thêm hiệu ứng confetti ở đây
        // confetti({
        //     particleCount: 100,
        //     spread: 70,
        //     origin: { y: 0.6 }
        // });
    }
}); 