// PhoneStore — TopZone Apple Luxury Lucky Wheel (High-DPI Canvas + Exact Prize Sync + Sound + Confetti)

(function () {
    const canvas = document.getElementById('luckyWheelCanvas');
    if (!canvas) return;

    const ctx = canvas.getContext('2d');
    const spinBtn = document.getElementById('spinButton');
    const bigSpinBtn = document.getElementById('bigSpinButton');
    const pointerEl = document.getElementById('lwPointer');
    const soundToggleBtn = document.getElementById('lwSoundToggle');
    const prizesData = window.LUCKY_WHEEL_PRIZES || [];

    // Build an 8-slice executive luxury palette
    const PALETTE = [
        { bg: '#0071e3', text: '#ffffff', sub: '#dbeafe' }, // Apple Blue
        { bg: '#262628', text: '#ffd60a', sub: '#d2d2d7' }, // Obsidian Gold
        { bg: '#b45309', text: '#ffffff', sub: '#fef3c7' }, // Titanium Amber
        { bg: '#1c1c1e', text: '#ffffff', sub: '#a1a1a6' }, // Deep Space Black
        { bg: '#2563eb', text: '#ffffff', sub: '#dbeafe' }, // Royal Tech Blue
        { bg: '#323236', text: '#ff9f00', sub: '#e5e5ea' }, // Matte Graphite
        { bg: '#991b1b', text: '#ffffff', sub: '#fee2e2' }, // Deep Crimson
        { bg: '#18181b', text: '#30d158', sub: '#a1a1a6' }  // Midnight Emerald
    ];

    // Ensure at least 8 slices for balanced aesthetics
    const segments = [];
    for (let i = 0; i < Math.max(prizesData.length, 8); i++) {
        if (i < prizesData.length) {
            segments.push({
                id: prizesData[i].id,
                code: prizesData[i].code,
                title: prizesData[i].label,
                sub: prizesData[i].code,
                isPrize: true,
                color: PALETTE[i % PALETTE.length]
            });
        } else {
            segments.push({
                id: null,
                code: '',
                title: 'May mắn',
                sub: 'Lần sau',
                isPrize: false,
                color: PALETTE[i % PALETTE.length]
            });
        }
    }

    const sliceCount = segments.length;
    const sliceAngle = (2 * Math.PI) / sliceCount;
    let currentRotation = 0; // radians
    let isSpinning = false;
    let soundEnabled = true;
    let audioCtx = null;

    function getAudioCtx() {
        if (!audioCtx && (window.AudioContext || window.webkitAudioContext)) {
            audioCtx = new (window.AudioContext || window.webkitAudioContext)();
        }
        return audioCtx;
    }

    function playTick() {
        if (!soundEnabled) return;
        try {
            const ac = getAudioCtx();
            if (!ac) return;
            const osc = ac.createOscillator();
            const gain = ac.createGain();
            osc.type = 'triangle';
            osc.frequency.setValueAtTime(920, ac.currentTime);
            osc.frequency.exponentialRampToValueAtTime(320, ac.currentTime + 0.035);
            gain.gain.setValueAtTime(0.08, ac.currentTime);
            gain.gain.exponentialRampToValueAtTime(0.001, ac.currentTime + 0.04);
            osc.connect(gain);
            gain.connect(ac.destination);
            osc.start();
            osc.stop(ac.currentTime + 0.045);
        } catch { }
    }

    function playWinChime() {
        if (!soundEnabled) return;
        try {
            const ac = getAudioCtx();
            if (!ac) return;
            [523.25, 659.25, 783.99, 1046.5].forEach((freq, idx) => {
                const osc = ac.createOscillator();
                const gain = ac.createGain();
                osc.type = 'sine';
                const t = ac.currentTime + idx * 0.1;
                osc.frequency.setValueAtTime(freq, t);
                gain.gain.setValueAtTime(0.1, t);
                gain.gain.exponentialRampToValueAtTime(0.001, t + 0.4);
                osc.connect(gain);
                gain.connect(ac.destination);
                osc.start(t);
                osc.stop(t + 0.42);
            });
        } catch { }
    }

    if (soundToggleBtn) {
        soundToggleBtn.addEventListener('click', function () {
            soundEnabled = !soundEnabled;
            this.innerHTML = soundEnabled
                ? '<i class="fas fa-volume-up me-1"></i>Âm thanh: Bật'
                : '<i class="fas fa-volume-mute me-1"></i>Âm thanh: Tắt';
        });
    }

    // Build 24 pulsing LED bulbs around the bezel
    const bezel = document.getElementById('lwBezel');
    if (bezel) {
        const ledCount = 24;
        for (let i = 0; i < ledCount; i++) {
            const led = document.createElement('span');
            led.className = 'lw-led';
            const deg = (360 / ledCount) * i;
            led.style.setProperty('--led-pos', `rotate(${deg}deg) translateY(-201px)`);
            led.style.transform = `rotate(${deg}deg) translateY(-201px)`;
            bezel.appendChild(led);
        }
        // Adjust LED radius dynamically on mobile
        function updateLedRadius() {
            const r = (bezel.clientWidth / 2) - 9;
            bezel.querySelectorAll('.lw-led').forEach((led, idx) => {
                const deg = (360 / ledCount) * idx;
                const pos = `rotate(${deg}deg) translateY(-${r}px)`;
                led.style.setProperty('--led-pos', pos);
                led.style.transform = pos;
            });
        }
        updateLedRadius();
        window.addEventListener('resize', updateLedRadius);
    }

    function drawWheel() {
        const dpr = window.devicePixelRatio || 1;
        const size = canvas.clientWidth || 384;
        const targetW = Math.round(size * dpr);
        if (canvas.width !== targetW || canvas.height !== targetW) {
            canvas.width = targetW;
            canvas.height = targetW;
        }
        ctx.save();
        ctx.setTransform(dpr, 0, 0, dpr, 0, 0);

        const cx = size / 2;
        const cy = size / 2;
        const radius = size / 2;

        ctx.clearRect(0, 0, size, size);
        ctx.translate(cx, cy);
        ctx.rotate(currentRotation);

        for (let i = 0; i < sliceCount; i++) {
            const start = i * sliceAngle - Math.PI / 2; // slice 0 starts at 12 o'clock
            const end = start + sliceAngle;
            const seg = segments[i];

            // Slice fill
            ctx.beginPath();
            ctx.moveTo(0, 0);
            ctx.arc(0, 0, radius, start, end);
            ctx.closePath();
            ctx.fillStyle = seg.color.bg;
            ctx.fill();

            // Subtle metallic divider line
            ctx.strokeStyle = 'rgba(255, 255, 255, 0.16)';
            ctx.lineWidth = 1.5;
            ctx.stroke();

            // Draw slice text aligned radially
            ctx.save();
            ctx.rotate(start + sliceAngle / 2);
            ctx.textAlign = 'right';
            ctx.textBaseline = 'middle';

            ctx.fillStyle = seg.color.text;
            ctx.font = `700 ${Math.max(12, Math.round(size * 0.038))}px Inter, -apple-system, sans-serif`;
            ctx.fillText(seg.title, radius - 18, -7);

            ctx.fillStyle = seg.color.sub;
            ctx.font = `600 ${Math.max(10, Math.round(size * 0.027))}px Inter, -apple-system, sans-serif`;
            ctx.fillText(seg.sub, radius - 18, 10);
            ctx.restore();

            // Metallic peg at slice boundary
            const pegX = Math.cos(start) * (radius - 7);
            const pegY = Math.sin(start) * (radius - 7);
            ctx.beginPath();
            ctx.arc(pegX, pegY, 3.2, 0, Math.PI * 2);
            ctx.fillStyle = '#e5e5ea';
            ctx.fill();
        }

        ctx.restore();
    }

    drawWheel();
    window.addEventListener('resize', drawWheel);
    window.addEventListener('load', drawWheel);
    if (typeof ResizeObserver !== 'undefined' && canvas.parentElement) {
        new ResizeObserver(() => drawWheel()).observe(canvas.parentElement);
    }

    // Confetti Burst
    function fireConfetti() {
        const c = document.getElementById('lwConfettiCanvas');
        if (!c) return;
        const cctx = c.getContext('2d');
        c.width = window.innerWidth;
        c.height = window.innerHeight;

        const colors = ['#0071e3', '#ffd60a', '#ff9f00', '#30d158', '#ff453a', '#ffffff'];
        const particles = Array.from({ length: 130 }, () => ({
            x: c.width / 2 + (Math.random() - 0.5) * 200,
            y: c.height * 0.42,
            vx: (Math.random() - 0.5) * 14,
            vy: -Math.random() * 14 - 4,
            size: Math.random() * 7 + 4,
            color: colors[Math.floor(Math.random() * colors.length)],
            rot: Math.random() * 360,
            vrot: (Math.random() - 0.5) * 12,
            life: 1
        }));

        function step() {
            cctx.clearRect(0, 0, c.width, c.height);
            let alive = false;
            particles.forEach(p => {
                p.x += p.vx;
                p.y += p.vy;
                p.vy += 0.36;
                p.rot += p.vrot;
                p.life -= 0.011;
                if (p.life > 0) {
                    alive = true;
                    cctx.save();
                    cctx.globalAlpha = p.life;
                    cctx.translate(p.x, p.y);
                    cctx.rotate((p.rot * Math.PI) / 180);
                    cctx.fillStyle = p.color;
                    cctx.fillRect(-p.size / 2, -p.size / 2, p.size, p.size * 0.6);
                    cctx.restore();
                }
            });
            if (alive) requestAnimationFrame(step);
            else cctx.clearRect(0, 0, c.width, c.height);
        }
        requestAnimationFrame(step);
    }

    function animateSpinToSlice(targetIndex, onDone) {
        // Slice i center is at angle (i + 0.5) * sliceAngle clockwise from 12 o'clock.
        // To land slice i under the 12 o'clock pointer, rotation mod 2pi must equal 2pi - (i + 0.5)*sliceAngle.
        const jitter = (Math.random() - 0.5) * (sliceAngle * 0.55);
        const targetMod = (2 * Math.PI - ((targetIndex + 0.5) * sliceAngle) + jitter + 2 * Math.PI) % (2 * Math.PI);
        const currentMod = ((currentRotation % (2 * Math.PI)) + 2 * Math.PI) % (2 * Math.PI);
        let delta = targetMod - currentMod;
        if (delta <= 0) delta += 2 * Math.PI;

        const extraSpins = 6 * 2 * Math.PI;
        const startRot = currentRotation;
        const endRot = startRot + extraSpins + delta;
        const duration = 5200;
        const startTime = performance.now();
        let lastSliceIdx = -1;

        function easeOutQuint(t) {
            return 1 - Math.pow(1 - t, 5);
        }

        function frame(now) {
            const elapsed = now - startTime;
            const t = Math.min(elapsed / duration, 1);
            currentRotation = startRot + (endRot - startRot) * easeOutQuint(t);
            drawWheel();

            // Tick sound & pointer bounce when crossing slice boundaries
            const norm = (((-currentRotation) % (2 * Math.PI)) + 2 * Math.PI) % (2 * Math.PI);
            const activeSlice = Math.floor(norm / sliceAngle);
            if (activeSlice !== lastSliceIdx) {
                lastSliceIdx = activeSlice;
                playTick();
                if (pointerEl) {
                    pointerEl.classList.add('tick');
                    setTimeout(() => pointerEl.classList.remove('tick'), 65);
                }
            }

            if (t < 1) {
                requestAnimationFrame(frame);
            } else {
                onDone();
            }
        }
        requestAnimationFrame(frame);
    }

    async function triggerSpin() {
        if (isSpinning) return;
        isSpinning = true;
        if (spinBtn) spinBtn.disabled = true;
        if (bigSpinBtn) {
            bigSpinBtn.disabled = true;
            bigSpinBtn.innerHTML = '<span class="spinner-border spinner-border-sm me-2"></span>Đang quay...';
        }

        try {
            const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value || '';
            const res = await fetch('/LuckyWheel/Spin', {
                method: 'POST',
                credentials: 'same-origin',
                headers: {
                    'Content-Type': 'application/json',
                    'Accept': 'application/json',
                    'RequestVerificationToken': token
                }
            });

            if (res.redirected || res.status === 401) {
                isSpinning = false;
                if (spinBtn) spinBtn.disabled = false;
                if (bigSpinBtn) {
                    bigSpinBtn.disabled = false;
                    bigSpinBtn.innerHTML = '<i class="fas fa-dharmachakra me-2"></i>Quay nhận Voucher ngay';
                }
                showResultModal(false, 'Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại để quay thưởng.', '', '', true);
                return;
            }

            const data = await res.json();

            if (!data.success) {
                isSpinning = false;
                if (spinBtn) spinBtn.disabled = false;
                if (bigSpinBtn) {
                    bigSpinBtn.disabled = false;
                    bigSpinBtn.innerHTML = '<i class="fas fa-dharmachakra me-2"></i>Quay nhận Voucher ngay';
                }
                showResultModal(false, data.message || 'Không thể quay lúc này.', '', '', !!data.requireLogin);
                return;
            }

            // Find exact matching slice index
            let targetIdx = segments.findIndex(s => data.voucherId && s.id === data.voucherId);
            if (targetIdx === -1) {
                targetIdx = segments.findIndex(s => !s.isPrize);
                if (targetIdx === -1) targetIdx = 0;
            }

            animateSpinToSlice(targetIdx, () => {
                isSpinning = false;
                if (data.hasVoucher) {
                    playWinChime();
                    fireConfetti();
                }
                showResultModal(data.hasVoucher, data.message, data.voucherCode, data.discountText);
                if (bigSpinBtn) {
                    bigSpinBtn.innerHTML = '<i class="fas fa-check me-2"></i>Đã nhận quà hôm nay';
                }
            });
        } catch (err) {
            console.error(err);
            isSpinning = false;
            if (spinBtn) spinBtn.disabled = false;
            if (bigSpinBtn) {
                bigSpinBtn.disabled = false;
                bigSpinBtn.innerHTML = '<i class="fas fa-dharmachakra me-2"></i>Quay ngay';
            }
            showResultModal(false, 'Có lỗi kết nối máy chủ, vui lòng thử lại sau.', '', '');
        }
    }

    function showResultModal(hasVoucher, message, voucherCode, discountText, requireLogin = false) {
        const msgBox = document.getElementById('resultMessage');
        const viewBtn = document.getElementById('viewVouchersBtn');

        if (hasVoucher && voucherCode) {
            msgBox.innerHTML = `
                <div class="mb-2" style="font-size: 3rem;">🎉</div>
                <h4 class="text-white fw-bold mb-1">Chúc Mừng Bạn Đã Trúng Quà!</h4>
                <p class="text-secondary small mb-3">${message}</p>
                <div class="lw-ticket-card">
                    <div class="small text-warning text-uppercase fw-semibold mb-2">Voucher Giảm ${discountText}</div>
                    <div class="lw-code-pill mb-3">
                        <span id="wonVoucherCode">${voucherCode}</span>
                        <button type="button" class="btn btn-sm btn-outline-light rounded-pill px-2 py-0" onclick="copyWonVoucher('${voucherCode}', this)" title="Sao chép mã">
                            <i class="far fa-copy"></i>
                        </button>
                    </div>
                    <div class="small text-muted">Mã đã được lưu tự động vào <strong>Kho Voucher</strong> của bạn.</div>
                </div>
            `;
            if (viewBtn) {
                viewBtn.href = '/Vouchers/MyVouchers';
                viewBtn.innerHTML = '<i class="fas fa-ticket-alt me-2"></i>Xem Kho Voucher';
                viewBtn.style.display = 'inline-flex';
            }
        } else {
            msgBox.innerHTML = `
                <div class="mb-2" style="font-size: 2.6rem;">${requireLogin ? '🔐' : '🍀'}</div>
                <h5 class="text-white fw-bold mb-2">${requireLogin ? 'Cần đăng nhập lại' : 'Thông báo'}</h5>
                <p class="text-secondary mb-0">${message}</p>
            `;
            if (viewBtn) {
                if (requireLogin) {
                    viewBtn.href = '/Account/Login?returnUrl=/LuckyWheel';
                    viewBtn.innerHTML = '<i class="fas fa-sign-in-alt me-2"></i>Đăng nhập ngay';
                    viewBtn.style.display = 'inline-flex';
                } else {
                    viewBtn.style.display = 'none';
                }
            }
        }

        const modal = bootstrap.Modal.getOrCreateInstance(document.getElementById('resultModal'));
        modal.show();
    }

    window.copyWonVoucher = function (code, btn) {
        navigator.clipboard.writeText(code).then(() => {
            btn.innerHTML = '<i class="fas fa-check text-success"></i>';
            setTimeout(() => (btn.innerHTML = '<i class="far fa-copy"></i>'), 1800);
        });
    };

    if (spinBtn && !spinBtn.disabled) spinBtn.addEventListener('click', triggerSpin);
    if (bigSpinBtn && !bigSpinBtn.disabled) bigSpinBtn.addEventListener('click', triggerSpin);
})();
