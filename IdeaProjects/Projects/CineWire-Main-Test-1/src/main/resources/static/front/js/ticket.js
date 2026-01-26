// ============================================
// TICKET PURCHASE MODAL - JavaScript
// Handles all ticket booking functionality
// ============================================

// Prices
const PRICES = {
    standard: 10,
    vip: 15
};

// State
let selectedDate = null;
let selectedTime = null;
let selectedCinema = null;
let selectedFormat = null; // 'DUB' or 'SUB'
let selectedLanguage = null;
let selectedSeats = [];
let currentScreening = null; // Store the matched screening object

// Detect whether server has injected screenings and whether we are in Thymeleaf time-card mode
const hasServerScreenings = typeof SERVER_SCREENINGS !== 'undefined' && Array.isArray(SERVER_SCREENINGS);
const hasThymeleafTimeCards = document.querySelector('.time-card[data-screening-id]') !== null;
const isThymeleafMode = hasServerScreenings && hasThymeleafTimeCards;
// In non-Thymeleaf pages (e.g. /user/ticket) we still want to use SERVER_SCREENINGS
const useServerData = hasServerScreenings;

// ============================================
// MODAL CONTROL
// ============================================

function openTicketModal(movieData = {}) {
    const modal = document.getElementById('ticketModal');
    modal.classList.add('active');
    document.body.style.overflow = 'hidden';

    // Populate movie data
    // Populate movie data only if provided (client-side mode)
    if (movieData.title) {
        document.getElementById('ticketMovieTitle').textContent = movieData.title;
        document.getElementById('ticketPoster').src = movieData.poster;
        // ... other fields

        // Store hidden data
        modal.dataset.videoId = movieData.videoId || '';
        modal.dataset.poster = movieData.poster || '';
        modal.dataset.genre = movieData.genre || '';
        modal.dataset.year = movieData.year || '';
    } else if (!useServerData) {
        // If not server mode and no data provided, we might be in trouble or it's empty
    }

    // Initialize booking interface for Thymeleaf /ticket page
    const scheduleSection = document.getElementById('scheduleSection');
    if (scheduleSection) {
        scheduleSection.style.display = 'none';
    }

    // Reset state
    selectedDate = null;
    selectedTime = null;
    selectedCinema = null;
    selectedFormat = null;
    selectedLanguage = null;
    selectedSeats = [];

    // Reset UI selections
    document.querySelectorAll('.date-card, .time-card, .cinema-card, .language-pill').forEach(el => el.classList.remove('active'));

    const dubContainer = document.getElementById('dubLanguageSelector');
    const subContainer = document.getElementById('subLanguageSelector');
    if (!isThymeleafMode) {
        if (dubContainer) dubContainer.innerHTML = '';
        if (subContainer) subContainer.innerHTML = '';
    }

    // Thymeleaf Mode Initialization
    if (isThymeleafMode) {
        // Cinemas are already rendered. Just ensure language/date/time sections are hidden until selection.
        document.getElementById('scheduleSection').style.display = 'none';

        // Maybe select first cinema if there is only one?
        const cinemas = document.querySelectorAll('.cinema-card');
        if (cinemas.length === 1) {
            cinemas[0].click();
        }
    } else {
        // Legacy JS Generation Mode
        generateCinemas();
    }

    updateSummary();
    updateSummaryDetails();
}

function closeTicketModal() {
    const modal = document.getElementById('ticketModal');
    modal.classList.remove('active');
    document.body.style.overflow = '';

    // Reset state
    resetBooking();
}

function resetBooking() {
    selectedDate = null;
    selectedTime = null;
    selectedCinema = null;
    selectedFormat = null;
    selectedLanguage = null;
    selectedSeats = [];
    updateSummary();
    updateSummaryDetails();

    // Reset UI selections
    document.querySelectorAll('.date-card, .time-card, .cinema-card, .language-pill').forEach(el => el.classList.remove('active'));

    const dubContainer = document.getElementById('dubLanguageSelector');
    const subContainer = document.getElementById('subLanguageSelector');
    if (!isThymeleafMode) {
        if (dubContainer) dubContainer.innerHTML = '';
        if (subContainer) subContainer.innerHTML = '';
    }

    const scheduleSection = document.getElementById('scheduleSection');
    if (scheduleSection) scheduleSection.style.display = 'none';
}

// Close on ESC key
document.addEventListener('keydown', (e) => {
    if (e.key === 'Escape') {
        closeTicketModal();
    }
});

// Close on overlay click
document.getElementById('ticketModal')?.addEventListener('click', (e) => {
    if (e.target.classList.contains('ticket-modal-overlay')) {
        closeTicketModal();
    }
});

// ============================================
// DATE SELECTION
// ============================================

function generateDates() {
    if (isThymeleafMode) {
        // In Thymeleaf mode, dates are pre-rendered. We just filter them based on constraints if needed.
        // For simplicity, if we blindly rendered ALL dates, we might want to hide ones not available for this cinema/lang.
        // To do that, we look at the invisible time cards!

        const timeCards = document.querySelectorAll('.time-card');
        const availableDates = new Set();

        timeCards.forEach(card => {
            // Check if this card matches current cinema/lang/format
            const cardTitle = card.getAttribute('data-cinema');
            const cardLang = card.getAttribute('data-lang');
            const cardFormat = card.getAttribute('data-format');

            if (cardTitle === selectedCinema &&
                cardLang === selectedLanguage &&
                cardFormat === selectedFormat) {
                availableDates.add(card.getAttribute('data-date'));
            }
        });

        // Hide/Show Date Cards
        document.querySelectorAll('.date-card').forEach(card => {
            const rawDate = card.getAttribute('data-date-raw'); // e.g. 2025-01-01
            if (availableDates.has(rawDate)) {
                card.style.display = 'flex';
            } else {
                card.style.display = 'none';
            }
        });
        return;
    }

    const dateSelector = document.getElementById('dateSelector');
    // ... legacy generation code ...
    if (!dateSelector) return;
    dateSelector.innerHTML = '';

    let dates = [];

    if (useServerData) {
        // Filter screenings by cinema, language, format
        const relevantScreenings = SERVER_SCREENINGS.filter(s =>
            s.cinema === selectedCinema &&
            s.language === selectedLanguage &&
            (s.format === 'DUBBED' ? 'DUB' : 'SUB') === selectedFormat
        );

        // Get unique formatted dates
        const uniqueDates = [...new Set(relevantScreenings.map(s => s.formattedDate))].sort();

        uniqueDates.forEach(dateStr => {
            const dateObj = new Date(dateStr);
            const dateCard = createDateCard(dateObj, dateStr); // Helper helper
            dateSelector.appendChild(dateCard);
        });

    } else {
        // Legacy 7-day logic
        const today = new Date();
        const days = ['Bazar', 'B.e', 'Ç.a', 'Ç', 'C.a', 'C', 'Ş'];
        const months = ['Yan', 'Fev', 'Mar', 'Apr', 'May', 'İyun', 'İyul', 'Avq', 'Sen', 'Okt', 'Noy', 'Dek'];

        for (let i = 0; i < 7; i++) {
            const date = new Date(today);
            date.setDate(today.getDate() + i);
            const dateCard = createDateCard(date);
            dateSelector.appendChild(dateCard);
        }
    }
}

function createDateCard(date, rawDateStr = null) {
    const days = ['Bazar', 'B.e', 'Ç.a', 'Ç', 'C.a', 'C', 'Ş'];
    const months = ['Yan', 'Fev', 'Mar', 'Apr', 'May', 'İyun', 'İyul', 'Avq', 'Sen', 'Okt', 'Noy', 'Dek'];

    const dateCard = document.createElement('div');
    dateCard.className = 'date-card';
    // Ensure we always have a raw date string in yyyy-MM-dd format for filtering
    let raw;
    if (rawDateStr) {
        raw = rawDateStr;
    } else {
        const year = date.getFullYear();
        const month = String(date.getMonth() + 1).padStart(2, '0');
        const day = String(date.getDate()).padStart(2, '0');
        raw = `${year}-${month}-${day}`;
    }
    dateCard.setAttribute('data-date-raw', raw);

    dateCard.onclick = () => selectDate(date, dateCard);

    const dayName = days[date.getDay()]; // Simplified for server mode

    dateCard.innerHTML = `
        <div class="date-card-day">${dayName}</div>
        <div class="date-card-date">${date.getDate()}</div>
        <div class="date-card-month">${months[date.getMonth()]}</div>
    `;
    return dateCard;
}

// Debugging helper
function debugLog(msg) {
    console.log('[TicketJS] ' + msg);
}

function selectDate(dateInput, element) {
    document.querySelectorAll('.date-card').forEach(card => card.classList.remove('active'));
    element.classList.add('active');

    if (typeof dateInput === 'string') {
        // Thymeleaf mode: dateInput is "2025-01-01"
        // Create a wrapper or Date object. Attach rawStr for robust comparison.
        selectedDate = new Date(dateInput);
        selectedDate.rawStr = dateInput;
        debugLog('Selected Date (String): ' + dateInput);
    } else {
        // Legacy / server-data mode: dateInput is Date object
        selectedDate = dateInput;
        // Try to read exact yyyy-MM-dd from the card when available
        const rawAttr = element ? element.getAttribute('data-date-raw') : null;
        if (rawAttr) {
            selectedDate.rawStr = rawAttr;
        } else if (useServerData) {
            // Fallback: derive yyyy-MM-dd from Date so SERVER_SCREENINGS filter works
            const year = selectedDate.getFullYear();
            const month = String(selectedDate.getMonth() + 1).padStart(2, '0');
            const day = String(selectedDate.getDate()).padStart(2, '0');
            selectedDate.rawStr = `${year}-${month}-${day}`;
        }
    }

    updateSummaryDetails();
    generateTimes();
    checkBookingValidity();
}

// ============================================
// TIME SELECTION
// ============================================

function generateTimes() {
    if (isThymeleafMode) {
        const timeSelector = document.getElementById('timeSelector');
        debugLog('Filtering times for: ' +
            'Cinema=' + selectedCinema +
            ', Date=' + (selectedDate ? selectedDate.rawStr : 'null') +
            ', Lang=' + selectedLanguage +
            ', Format=' + selectedFormat);

        // Filter existing time cards
        let hasVisible = false;

        document.querySelectorAll('.time-card').forEach(card => {
            const cardCinema = card.getAttribute('data-cinema');
            const cardDate = card.getAttribute('data-date');
            const cardLang = card.getAttribute('data-lang');
            const cardFormat = card.getAttribute('data-format');

            // If tarix hələ seçilməyibsə, heç bir time-card göstərmirik
            const dateStr = selectedDate && selectedDate.rawStr ? selectedDate.rawStr : null;

            // Check match with selected state (all filters must be set)
            const match = (
                !!selectedCinema &&
                !!selectedLanguage &&
                !!selectedFormat &&
                !!dateStr &&
                cardCinema === selectedCinema &&
                cardDate === dateStr &&
                cardLang === selectedLanguage &&
                cardFormat === selectedFormat
            );

            if (match) {
                // console.log('Match found for time: ' + card.textContent);
                card.style.display = 'flex';
                card.classList.remove('hidden-screening-card');
                hasVisible = true;
            } else {
                card.style.display = 'none';
            }
        });

        debugLog('Visible times count: ' + (hasVisible ? 'SOME' : 'NONE'));

        const noMsg = document.getElementById('noScreeningsMsg');
        if (noMsg) noMsg.style.display = hasVisible ? 'none' : 'block';

        return;
    }


    const timeSelector = document.getElementById('timeSelector');
    // ... legacy code ...
    if (!timeSelector) return;
    timeSelector.innerHTML = '';

    let times = [];
    if (useServerData) {
        if (!selectedDate || !selectedDate.rawStr) return;

        // Find matching screenings
        const relevantScreenings = SERVER_SCREENINGS.filter(s =>
            s.cinema === selectedCinema &&
            s.language === selectedLanguage &&
            (s.format === 'DUBBED' ? 'DUB' : 'SUB') === selectedFormat &&
            s.formattedDate === selectedDate.rawStr
        );
        times = [...new Set(relevantScreenings.map(s => s.time))].sort();
    } else {
        times = ['10:00', '13:30', '16:45', '19:20', '22:00'];
    }

    const now = new Date();

    times.forEach(time => {
        const timeCard = document.createElement('div');
        timeCard.className = 'time-card';

        // ... (disable old times check omitted for brevity in server mode or reused)
        timeCard.textContent = time;
        timeCard.onclick = () => {
            selectTime(time, timeCard);
        };
        timeSelector.appendChild(timeCard);
    });
}

function selectTime(screeningId, element) {
    document.querySelectorAll('.time-card').forEach(card => card.classList.remove('active'));
    element.classList.add('active');

    // If screeningId is passed (Thymeleaf mode), element is the card
    // If time string is passed (Legacy mode), element is the card

    if (isThymeleafMode) {
        const timeEl = element.querySelector('.time-text');
        selectedTime = timeEl ? timeEl.textContent.trim() : element.textContent.trim();
        // Parse attributes for pricing
        const priceStd = parseFloat(element.getAttribute('data-price-std'));
        const priceVip = parseFloat(element.getAttribute('data-price-vip'));

        currentScreening = {
            id: screeningId,
            priceStandard: priceStd,
            priceVip: priceVip
        };

        // Fetch taken seats for this screening
        fetch(`/api/bookings/taken-seats/${screeningId}`)
            .then(response => response.json())
            .then(takenSeats => {
                // takenSeats is array of {row, seat}
                // We need to map this to our seat ID format 'RowSeat' e.g. '12'
                const takenIds = takenSeats.map(s => `${s.row}${s.seat}`);
                generateSeatMap(takenIds);
            })
            .catch(err => {
                console.error('Error fetching seats:', err);
                generateSeatMap([]); // Fallback to empty if error
            });

    } else {
        selectedTime = screeningId; // in legacy mode, first arg is time string
        // ... legacy server data logic ...
        generateSeatMap(); // Legacy random
    }

    updateSummaryDetails();
    checkBookingValidity();
}

// ============================================
// CINEMA SELECTION
// ============================================

function generateCinemas() {
    const cinemaSelector = document.getElementById('cinemaSelector');
    if (!cinemaSelector) return;
    cinemaSelector.innerHTML = '';

    let cinemas = [];
    if (useServerData) {
        cinemas = [...new Set(SERVER_SCREENINGS.map(s => s.cinema))];
    } else {
        cinemas = ['Park Bulvar', 'Metro Park', 'Flame Towers', 'Zagulba', 'Shahdag'];
    }

    cinemas.forEach((cinema, index) => {
        const cinemaCard = document.createElement('div');
        cinemaCard.className = 'cinema-card';
        cinemaCard.textContent = cinema;
        cinemaCard.onclick = () => selectCinema(cinema, cinemaCard);

        if (index === 0) {
            cinemaCard.classList.add('active');
            selectedCinema = cinema;
        }
        cinemaSelector.appendChild(cinemaCard);
    });
}

function selectCinema(cinema, element) {
    document.querySelectorAll('.cinema-card').forEach(card => card.classList.remove('active'));
    element.classList.add('active');

    selectedCinema = cinema;

    // Changing cinema resets language selection and reloads available languages
    selectedFormat = null;
    selectedLanguage = null;
    generateLanguagesForCinema(cinema);

    // Also reset lower-level selections that depend on cinema
    selectedDate = null;
    selectedTime = null;
    selectedSeats = [];
    currentScreening = null;

    // Reflect cinema change immediately in summary and button state
    updateSummary();
    updateSummaryDetails();
    checkBookingValidity();
}

// ============================================
// LANGUAGE SELECTION (DUB / SUB GROUPS)
// ============================================
function generateLanguagesForCinema(cinema) {
    const dubContainer = document.getElementById('dubLanguageSelector');
    const subContainer = document.getElementById('subLanguageSelector');
    if (!dubContainer || !subContainer) return;

    dubContainer.innerHTML = '';
    subContainer.innerHTML = '';

    // Arrays to store available languages for each format
    let dubLanguages = [];
    let subLanguages = [];

    if (useServerData) {
        const cinemaScreenings = SERVER_SCREENINGS.filter(s => s.cinema === cinema);

        cinemaScreenings.forEach(s => {
            const lang = s.language;
            if (s.format === 'DUBBED') {
                if (!dubLanguages.includes(lang)) dubLanguages.push(lang);
            } else if (s.format === 'SUBTITLED') {
                if (!subLanguages.includes(lang)) subLanguages.push(lang);
            }
        });
    } else if (isThymeleafMode) {
        // In Thymeleaf mode, we might just show/hide language pills if we want strictly valid ones
        // For simplicity, we show all since filtering dates/times handles invalid paths effectively.
        // OR we can filter them similarly to dates: look ahead at screenings.

        const timeCards = document.querySelectorAll('.time-card');
        const availableLangs = new Set(); // e.g. 'EN-DUB'

        timeCards.forEach(card => {
            if (card.getAttribute('data-cinema') === cinema) {
                availableLangs.add(card.getAttribute('data-lang') + '-' + card.getAttribute('data-format'));
            }
        });

        // Toggle visibility of format groups or pills
        document.querySelectorAll('.language-pill').forEach(pill => {
            const lang = pill.getAttribute('data-lang');
            const format = pill.closest('.language-format-group').getAttribute('data-format');

            if (availableLangs.has(lang + '-' + format)) {
                pill.style.display = 'inline-block';
            } else {
                pill.style.display = 'none';
            }
        });

        // Hide empty groups? Optional.

        // We do NOT append pills here, they are static in HTML. 
        // Just return to skip legacy generation.
        return;
    } else {
        // Fallback or static map for pure client-side test
        const cinemaLanguagesMap = {
            'Park Bulvar': ['AZ', 'EN', 'RU'],
            // ...
        }
        // ...
    }

    // Render Dubs
    dubLanguages.forEach(language => {
        const dubEl = document.createElement('div');
        dubEl.className = 'language-pill';
        dubEl.textContent = language;
        dubEl.onclick = () => selectLanguage('DUB', language, dubEl);
        dubContainer.appendChild(dubEl);
    });

    // Render Subs
    subLanguages.forEach(language => {
        const subEl = document.createElement('div');
        subEl.className = 'language-pill';
        subEl.textContent = language;
        subEl.onclick = () => selectLanguage('SUB', language, subEl);
        subContainer.appendChild(subEl);
    });

    // Reset dependent state when cinema changes
    selectedFormat = null;
    selectedLanguage = null;
    selectedDate = null;
    selectedTime = null;
    selectedSeats = [];
    currentScreening = null;

    const scheduleSection = document.getElementById('scheduleSection');
    if (scheduleSection) scheduleSection.style.display = 'none';

    updateSummary();
    updateSummaryDetails();
    checkBookingValidity();
}

function selectLanguage(format, language, element) {
    document.querySelectorAll('.language-pill').forEach(el => el.classList.remove('active'));
    element.classList.add('active');

    selectedFormat = format;
    selectedLanguage = language;

    const scheduleSection = document.getElementById('scheduleSection');
    if (scheduleSection) {
        scheduleSection.style.display = 'block';
        scheduleSection.scrollIntoView({ behavior: 'smooth', block: 'start' });
    }

    // Reset schedule state and generate UI for the selected language
    selectedDate = null;
    selectedTime = null;
    selectedSeats = [];

    generateDates();
    generateTimes();
    generateDates();
    generateTimes();
    // Don't generate map immediately on language select, wait for time select
    // generateSeatMap(); 

    updateSummary();
    updateSummaryDetails();
    checkBookingValidity();
}

// ============================================
// SEAT SELECTION
// ============================================

function generateSeatMap(takenSeatIds = null) {
    const seatMap = document.getElementById('seatMap');
    if (!seatMap) return;
    seatMap.innerHTML = '';

    const rows = ['1', '2', '3', '4', '5', '6'];
    const seatsPerRow = 8;
    const vipRows = ['3', '4'];

    // If takenSeatIds is provided (from API), use it. Otherwise use random (legacy/demo)
    const takenSeats = takenSeatIds !== null ? takenSeatIds : generateRandomTakenSeats(rows, seatsPerRow);

    rows.forEach(row => {
        const seatRow = document.createElement('div');
        seatRow.className = 'seat-row';

        const label = document.createElement('div');
        label.className = 'seat-row-label';
        label.textContent = row;
        seatRow.appendChild(label);

        for (let i = 1; i <= seatsPerRow; i++) {
            if (i === seatsPerRow / 2 + 1) {
                const spacer = document.createElement('div');
                spacer.className = 'seat-spacer';
                seatRow.appendChild(spacer);
            }

            const seat = document.createElement('div');
            seat.className = 'seat';
            const seatId = `${row}${i}`;

            if (vipRows.includes(row)) seat.classList.add('vip');

            if (takenSeats.includes(seatId)) {
                seat.classList.add('taken');
            } else {
                seat.onclick = () => toggleSeat(row, i, seat);
            }

            seat.dataset.seatId = seatId;
            seatRow.appendChild(seat);
        }
        seatMap.appendChild(seatRow);
    });
}

function generateRandomTakenSeats(rows, seatsPerRow) {
    const taken = [];
    const count = Math.floor(Math.random() * 15) + 5;
    for (let i = 0; i < count; i++) {
        const row = rows[Math.floor(Math.random() * rows.length)];
        const seat = Math.floor(Math.random() * seatsPerRow) + 1;
        const seatId = `${row}${seat}`;
        if (!taken.includes(seatId)) taken.push(seatId);
    }
    return taken;
}

function toggleSeat(row, seatNum, element) {
    const seatId = `${row}${seatNum}`;
    const index = selectedSeats.findIndex(s => s.id === seatId);

    if (index > -1) {
        selectedSeats.splice(index, 1);
        element.classList.remove('selected');
    } else {
        const isVip = element.classList.contains('vip');

        // Determine price
        let price = isVip ? PRICES.vip : PRICES.standard;
        if (useServerData && currentScreening) {
            price = isVip ? (currentScreening.priceVip || PRICES.vip) : (currentScreening.priceStandard || PRICES.standard);
        }

        selectedSeats.push({
            id: seatId,
            row: row,
            seat: seatNum,
            type: isVip ? 'vip' : 'standard',
            price: price
        });
        element.classList.add('selected');
    }

    updateSummary();
    updateSummaryDetails();
    checkBookingValidity();
}

// ============================================
// SUMMARY & PRICE CALCULATION
// ============================================

function updateSummaryDetails() {
    const summaryDate = document.getElementById('summaryDate');
    const summaryTime = document.getElementById('summaryTime');
    const summaryCinema = document.getElementById('summaryCinema');
    const summaryLanguage = document.getElementById('summaryLanguage');
    const summarySeats = document.getElementById('summarySeats');

    if (summaryDate) summaryDate.textContent = selectedDate ? selectedDate.toLocaleDateString('az-AZ') : '-';
    if (summaryTime) summaryTime.textContent = selectedTime || '-';
    if (summaryCinema) summaryCinema.textContent = selectedCinema || '-';
    if (summaryLanguage) summaryLanguage.textContent = formatLanguageLabel(selectedLanguage, selectedFormat) || '-';

    if (summarySeats) {
        if (selectedSeats.length > 0) {
            summarySeats.textContent = selectedSeats.map(s => `${s.row}-ci sıra ${s.seat}-cü yer`).join(', ');
        } else {
            summarySeats.textContent = '-';
        }
    }
}

function formatLanguageLabel(language, format) {
    if (!language) return '';
    const labelMap = {
        AZ: 'Azərbaycanca',
        EN: 'İngiliscə',
        RU: 'Rusca',
        TR: 'Türkcə'
    };
    const base = labelMap[language] || language;
    if (format === 'SUB') return `${base} altyazılı`;
    if (format === 'DUB') return `${base} dublaj`;
    return base;
}

function updateSummary() {
    const totalPriceEl = document.getElementById('totalPrice');
    if (!totalPriceEl) return;

    if (selectedSeats.length === 0) {
        totalPriceEl.textContent = '0';
        return;
    }

    const total = selectedSeats.reduce((sum, seat) => sum + seat.price, 0);
    animateValue('totalPrice', parseInt(totalPriceEl.textContent) || 0, total, 300);
}

function animateValue(id, start, end, duration) {
    const element = document.getElementById(id);
    if (!element) return;
    const range = end - start;
    const increment = range / (duration / 16);
    let current = start;

    const timer = setInterval(() => {
        current += increment;
        if ((increment > 0 && current >= end) || (increment < 0 && current <= end)) {
            current = end;
            clearInterval(timer);
        }
        element.textContent = Math.round(current);
    }, 16);
}

// ============================================
// VALIDATION & PURCHASE
// ============================================

function checkBookingValidity() {
    const purchaseBtn = document.getElementById('purchaseBtn');
    if (!purchaseBtn) return;
    const isValid = selectedDate && selectedTime && selectedCinema && selectedLanguage && selectedSeats.length > 0;
    purchaseBtn.disabled = !isValid;
}

function completePurchase() {
    if (!selectedDate || !selectedTime || !selectedCinema || !selectedLanguage || selectedSeats.length === 0) {
        alert('Zəhmət olmasa bütün məlumatları doldurun!');
        return;
    }

    const total = selectedSeats.reduce((sum, seat) => sum + seat.price, 0);
    const orderData = {
        movie: {
            title: document.getElementById('ticketMovieTitle').textContent,
            poster: document.getElementById('ticketPoster').src
        },
        booking: {
            date: selectedDate.toLocaleDateString('az-AZ'),
            time: selectedTime,
            cinema: selectedCinema,
            language: selectedLanguage,
            seats: selectedSeats.map(s => s.id),
            total: total
        }
    };

    sessionStorage.setItem('cw_ticket_order', JSON.stringify(orderData));

    // Optional: Create booking immediately in DB? 
    // The user requested: "kimse yer secib sifaris verende hemin yerin tutldugu db den cekilib"
    // Usually this means after checkout. But if we want to ensure it's saved now:

    if (currentScreening && currentScreening.id) {
        const bookingReq = {
            screeningId: currentScreening.id,
            seats: selectedSeats.map(s => ({
                row: s.row,
                seat: s.seat,
                type: s.type
            }))
        };

        fetch('/api/bookings/create', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(bookingReq)
        }).then(res => {
            if (res.ok) {
                window.location.href = (typeof CHECKOUT_URL !== 'undefined') ? CHECKOUT_URL : 'checkout.html';
            } else {
                alert('Sifariş yaradılarkən xəta baş verdi. Zəhmət olmasa yenidən cəhd edin.');
            }
        }).catch(err => {
            console.error('Booking err:', err);
            // Fallback: still go to checkout? Maybe valid for Guest flow handling later. 
            // But for this task "taken db", we rely on this POST.
            alert('Sifariş xətası.');
        });
    } else {
        window.location.href = (typeof CHECKOUT_URL !== 'undefined') ? CHECKOUT_URL : 'checkout.html';
    }
}

// ============================================
// INITIALIZATION
// ============================================

document.addEventListener('DOMContentLoaded', () => {
    const urlParams = new URLSearchParams(window.location.search);
    const path = window.location.pathname || '';

    // Legacy static behaviour: open via query params
    if (urlParams.get('autoopen') === 'true') {
        openTicketModal({
            title: urlParams.get('title') || 'The Dark Knight',
            poster: urlParams.get('poster') || '',
            genre: urlParams.get('genre') || '',
            year: urlParams.get('year') || '',
            rating: '9.0',
            duration: '152'
        });
        // Thymeleaf /ticket route: modal is the full page, initialize booking UI
    } else if (path.includes('/ticket')) {
        openTicketModal();
    }
});
