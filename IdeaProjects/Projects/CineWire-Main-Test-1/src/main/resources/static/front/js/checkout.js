function safeText(el, text) {
    if (!el) return;
    el.textContent = text;
}

function escapeHtml(str) {
    return String(str)
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;')
        .replace(/'/g, '&#039;');
}

function renderOrderSummary(order) {
    const posterEl = document.getElementById('summaryPoster');
    const titleEl = document.getElementById('summaryMovieTitle');
    const metaEl = document.getElementById('summaryMovieMeta');

    const dateEl = document.getElementById('summaryDate');
    const timeEl = document.getElementById('summaryTime');
    const cinemaEl = document.getElementById('summaryCinema');

    const seatCountEl = document.getElementById('summarySeatCount');
    const seatsEl = document.getElementById('summarySeats');
    const totalEl = document.getElementById('summaryTotal');

    if (!order) {
        safeText(titleEl, '-');
        safeText(metaEl, '-');
        safeText(dateEl, '-');
        safeText(timeEl, '-');
        safeText(cinemaEl, '-');
        safeText(seatCountEl, '-');
        safeText(seatsEl, '-');
        safeText(totalEl, '0');
        if (posterEl) posterEl.removeAttribute('src');
        return;
    }

    const movie = order.movie || {};
    const booking = order.booking || {};

    if (posterEl) {
        if (movie.poster) posterEl.src = movie.poster;
        else posterEl.removeAttribute('src');
    }

    safeText(titleEl, movie.title || '-');

    const metaParts = [];
    if (movie.genre) metaParts.push(movie.genre);
    if (movie.year) metaParts.push(movie.year);
    if (movie.duration) metaParts.push(movie.duration);
    safeText(metaEl, metaParts.length ? metaParts.join(' • ') : '-');

    safeText(dateEl, booking.date || '-');
    safeText(timeEl, booking.time || '-');
    safeText(cinemaEl, booking.cinema || '-');

    const seats = Array.isArray(booking.seats) ? booking.seats : [];
    safeText(seatCountEl, seats.length ? String(seats.length) : '-');

    if (seatsEl) {
        if (!seats.length) {
            seatsEl.textContent = '-';
        } else {
            seatsEl.innerHTML = seats
                .map(s => `Row ${escapeHtml(s.row)} Seat ${escapeHtml(s.seat)}${s.type === 'vip' ? ' (VIP)' : ''}`)
                .join('<br>');
        }
    }

    const total = typeof booking.total === 'number' ? booking.total : 0;
    safeText(totalEl, String(total));
}

function validateEmail(email) {
    return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(String(email).trim());
}

function validatePhone(phone) {
    const cleaned = String(phone).replace(/\s+/g, '').trim();
    return cleaned.length >= 7;
}

document.addEventListener('DOMContentLoaded', () => {
    let order = null;
    try {
        order = JSON.parse(sessionStorage.getItem('cw_ticket_order') || 'null');
    } catch {
        order = null;
    }

    renderOrderSummary(order);

    const form = document.getElementById('checkoutForm');
    const emailInput = document.getElementById('email');
    const phoneInput = document.getElementById('phone');

    // Payment inputs
    const cardName = document.getElementById('cardName');
    const cardNumber = document.getElementById('cardNumber');
    const cardExpiry = document.getElementById('cardExpiry');
    const cardCvc = document.getElementById('cardCvc');
    const payBtn = document.getElementById('payButton');
    const btnText = payBtn.querySelector('.btn-text');
    const btnSpinner = payBtn.querySelector('.spinner');
    const btnTotal = document.getElementById('btnTotal');

    const errorFields = {
        email: document.getElementById('emailError'),
        phone: document.getElementById('phoneError'),
        cardName: document.getElementById('cardNameError'),
        cardNumber: document.getElementById('cardNumberError'),
        cardExpiry: document.getElementById('cardExpiryError'),
        cardCvc: document.getElementById('cardCvcError')
    };

    const successEl = document.getElementById('formSuccess');

    // Display total in button
    if (order && order.booking && typeof order.booking.total === 'number') {
        safeText(btnTotal, order.booking.total);
    }

    // Formatters
    if (cardNumber) {
        cardNumber.addEventListener('input', (e) => {
            let v = e.target.value.replace(/\D/g, '').substring(0, 16);
            v = v.match(/.{1,4}/g)?.join(' ') || v;
            e.target.value = v;
        });
    }

    if (cardExpiry) {
        cardExpiry.addEventListener('input', (e) => {
            let v = e.target.value.replace(/\D/g, '').substring(0, 4);
            if (v.length >= 2) {
                v = v.substring(0, 2) + '/' + v.substring(2);
            }
            e.target.value = v;
        });
    }

    if (!form) return;

    form.addEventListener('submit', (e) => {
        e.preventDefault();

        // Clear errors
        Object.values(errorFields).forEach(el => { if (el) el.textContent = ''; });
        if (successEl) successEl.textContent = '';

        // Validation
        let isValid = true;
        const email = emailInput.value.trim();
        const phone = phoneInput.value.trim();

        if (!validateEmail(email)) {
            errorFields.email.textContent = 'Düzgün email daxil edin.';
            isValid = false;
        }

        if (!validatePhone(phone)) {
            errorFields.phone.textContent = 'Düzgün telefon nömrəsi daxil edin (+994...).';
            isValid = false;
        }

        // Mock Payment Validation
        if (!cardName.value.trim()) {
            errorFields.cardName.textContent = 'Ad daxil edin.';
            isValid = false;
        }
        if (cardNumber.value.replace(/\s/g, '').length < 16) {
            errorFields.cardNumber.textContent = '16 rəqəmli nömrə daxil edin.';
            isValid = false;
        }
        if (cardExpiry.value.length < 5) {
            errorFields.cardExpiry.textContent = 'MM/YY';
            isValid = false;
        }
        if (cardCvc.value.length < 3) {
            errorFields.cardCvc.textContent = '3 rəqəm';
            isValid = false;
        }

        if (!isValid) return;

        // Start Mock Payment
        payBtn.disabled = true;
        btnText.style.display = 'none';
        btnSpinner.style.display = 'inline-block';

        // Simulate network request
        setTimeout(() => {
            payBtn.disabled = false;
            btnText.style.display = 'inline-block';
            btnSpinner.style.display = 'none';

            // Success
            successEl.textContent = 'Ödəniş uğurlu oldu! Biletiniz email ünvanına göndərildi.';
            form.reset();
            sessionStorage.removeItem('cw_ticket_order');

            // Redirect after delay
            setTimeout(() => {
                window.location.href = '/';
            }, 3000);

        }, 2000);
    });
});
