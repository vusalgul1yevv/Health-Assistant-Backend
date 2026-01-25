/* ============================================
   CINEMAX - Modern Cinema Platform
   JavaScript Functionality
   ============================================ */

// ===== Global Variables =====
let currentHeroSlide = 0;
let heroSlideInterval;
let upNextState = {
    track: null,
    viewport: null,
    templates: [],
    originalCount: 0,
    itemHeight: 0,
    visibleCount: 0,
    headIndex: 0,
    isReady: false,
    isAnimating: false
};
let currentMoviesPosition = {
    current: 0,
    coming: 0,
    top: 0
};
let couponSlideIndex = 0;
let movieSliderIntervals = {
    current: null,
    coming: null,
    top: null
};
const movieSliderScrollRaf = new WeakMap();

function animateScrollLeft(element, targetLeft, duration = 520) {
    if (!element) return Promise.resolve();

    const startLeft = element.scrollLeft;
    const maxLeft = Math.max(0, element.scrollWidth - element.clientWidth);
    const clampedTarget = Math.max(0, Math.min(maxLeft, targetLeft));
    const delta = clampedTarget - startLeft;
    if (!delta) return Promise.resolve();

    const running = movieSliderScrollRaf.get(element);
    if (running) cancelAnimationFrame(running);

    const startTime = performance.now();

    const easeInOutCubic = (t) => {
        return t < 0.5 ? 4 * t * t * t : 1 - Math.pow(-2 * t + 2, 3) / 2;
    };

    return new Promise((resolve) => {
        const step = (now) => {
            const t = Math.min(1, (now - startTime) / duration);
            const eased = easeInOutCubic(t);
            element.scrollLeft = startLeft + delta * eased;

            if (t < 1) {
                const id = requestAnimationFrame(step);
                movieSliderScrollRaf.set(element, id);
            } else {
                movieSliderScrollRaf.delete(element);
                resolve();
            }
        };

        const id = requestAnimationFrame(step);
        movieSliderScrollRaf.set(element, id);
    });
}

// Helper function to get metrics for movie sliders
function getMovieSliderMetrics(sliderType) {
    const slider = document.getElementById(sliderType + 'MoviesSlider');
    if (!slider) return null;

    const viewportWidth = slider.getBoundingClientRect().width;
    const firstCard = slider.children[0];
    if (!firstCard) return null;

    const cardWidth = firstCard.getBoundingClientRect().width;
    const sliderStyles = window.getComputedStyle(slider);
    const gap = parseFloat(sliderStyles.gap || sliderStyles.columnGap || '0') || 0;
    const step = cardWidth + gap;

    const visibleCards = Math.max(1, Math.floor((viewportWidth + gap) / step));
    const totalCards = slider.children.length;
    const maxPosition = Math.max(0, totalCards - visibleCards);

    const maxScrollLeft = Math.max(0, slider.scrollWidth - slider.clientWidth);

    return { slider, cardWidth, gap, step, visibleCards, totalCards, maxPosition, maxScrollLeft };
}

// ===== Document Ready =====
document.addEventListener('DOMContentLoaded', function () {
    setNavbarHeightCssVar();
    initializeHeroSlider();
    initializeNavbar();
    initializeCouponSlider();
    initializeMovieSliders();
    
    // Explicitly update positions on load to ensure buttons are correct
    setTimeout(() => {
        updateMovieSliderPosition('current');
        updateMovieSliderPosition('coming');
        updateMovieSliderPosition('top');
    }, 100);
});

function setNavbarHeightCssVar() {
    const navbar = document.getElementById('mainNavbar');
    if (!navbar) return;
    const h = Math.round(navbar.offsetHeight || 0);
    if (h) {
        document.documentElement.style.setProperty('--navbar-height', `${h}px`);
    }
}

// ===== Hero Slider Functionality =====
function initializeHeroSlider() {
    const slides = document.querySelectorAll('.hero-slide');
    if (slides.length === 0) return;

    initializeUpNextSlider();

    // Start auto-sliding
    startHeroAutoSlide();

    // Pause on hover
    const heroSection = document.querySelector('.hero-section');
    if (heroSection) {
        heroSection.addEventListener('mouseenter', stopHeroAutoSlide);
        heroSection.addEventListener('mouseleave', startHeroAutoSlide);
    }
}

function startHeroAutoSlide() {
    stopHeroAutoSlide(); // Clear any existing interval
    heroSlideInterval = setInterval(() => {
        changeHeroSlide(1);
    }, 5000); // Change slide every 5 seconds
}

function stopHeroAutoSlide() {
    if (heroSlideInterval) {
        clearInterval(heroSlideInterval);
        heroSlideInterval = null;
    }
}

function changeHeroSlide(direction) {
    const slides = document.querySelectorAll('.hero-slide');
    if (slides.length === 0) return;

    const previousIndex = currentHeroSlide;
    const total = slides.length;

    // Calculate next index
    let nextIndex;
    if (direction === 1) {
        nextIndex = (currentHeroSlide + 1) % total;
    } else {
        nextIndex = (currentHeroSlide - 1 + total) % total;
    }

    const currentSlide = slides[currentHeroSlide];
    const nextSlide = slides[nextIndex];

    // Ensure transitions are enabled
    const duration = 1200; // Match CSS transition duration

    if (direction === 1) {
        // NEXT: Slide current to Left, Next enters from Right

        // Prepare next slide (ensure it's starting from right)
        nextSlide.style.transition = 'none';
        nextSlide.style.transform = 'translate3d(100%, 0, 0)';
        nextSlide.style.opacity = '1'; // Make it visible for the move, or keep 0 and fade in? 
        // CSS has opacity transition too. Let's keep it consistent.
        // Actually, active class handles opacity 1. Inactive is 0.
        // Let's force it:

        void nextSlide.offsetWidth; // Force reflow

        // Animate Current -> Left
        currentSlide.style.transition = `transform ${duration}ms cubic-bezier(0.22, 1, 0.36, 1), opacity ${duration}ms ease`;
        currentSlide.style.transform = 'translate3d(-100%, 0, 0)';
        currentSlide.classList.remove('active');

        // Animate Next -> Center
        nextSlide.style.transition = `transform ${duration}ms cubic-bezier(0.22, 1, 0.36, 1), opacity ${duration}ms ease`;
        nextSlide.style.transform = 'translate3d(0, 0, 0)';
        nextSlide.classList.add('active');

    } else {
        // PREV: Slide current to Right, Next enters from Left

        // Prepare next slide at Left
        nextSlide.style.transition = 'none';
        nextSlide.style.transform = 'translate3d(-100%, 0, 0)';

        void nextSlide.offsetWidth; // Force reflow

        // Animate Current -> Right
        currentSlide.style.transition = `transform ${duration}ms cubic-bezier(0.22, 1, 0.36, 1), opacity ${duration}ms ease`;
        currentSlide.style.transform = 'translate3d(100%, 0, 0)';
        currentSlide.classList.remove('active');

        // Animate Next -> Center
        nextSlide.style.transition = `transform ${duration}ms cubic-bezier(0.22, 1, 0.36, 1), opacity ${duration}ms ease`;
        nextSlide.style.transform = 'translate3d(0, 0, 0)';
        nextSlide.classList.add('active');
    }

    currentHeroSlide = nextIndex;
    updateUpNextForHeroChange(previousIndex, currentHeroSlide, direction);
    startHeroAutoSlide();

    // Clean up after transition
    setTimeout(() => {
        // Ensure only the active slide is visible and others are reset if needed
        slides.forEach((slide, index) => {
            if (index !== currentHeroSlide) {
                // Keep them off-screen right by default, but be careful not to jump if we just moved it
                // If it was the one moved to left (-100%), we can move it to right (100%) now silently
                slide.style.transition = 'none';
                slide.style.transform = 'translate3d(100%, 0, 0)';
                slide.classList.remove('active');
            }
        });
    }, duration);
}

function initializeUpNextSlider() {
    const track = document.getElementById('upNextTrack');
    if (!track) return;

    const viewport = track.closest('.upnext-viewport');
    if (!viewport) return;


    const originals = Array.from(track.children);
    if (originals.length === 0) return;

    upNextState.track = track;
    upNextState.viewport = viewport;
    upNextState.templates = originals.map((n) => n.cloneNode(true));
    upNextState.originalCount = upNextState.templates.length;
    upNextState.headIndex = currentHeroSlide;

    // Clear and rebuild a gapless list that always fills the viewport (and keeps looping)
    track.innerHTML = '';
    upNextState.isReady = true;

    // Defer measuring until layout is stable
    requestAnimationFrame(() => {
        rebuildUpNextTrack();

        track.addEventListener('transitionend', () => {
            if (!upNextState.isReady || !upNextState.isAnimating) return;

            upNextState.isAnimating = false;
            track.classList.remove('animating');
            track.style.transform = 'translate3d(0, 0px, 0)';

            // After an upward animation, we always remove the first element
            // and append the next one so there is never empty space.
            if (track.dataset.direction === 'up') {
                const removeNode = track.firstElementChild;
                if (removeNode) removeNode.remove();

                const appendIndex = (upNextState.headIndex + upNextState.visibleCount - 1) % upNextState.originalCount;
                track.appendChild(upNextState.templates[appendIndex].cloneNode(true));
            } else if (track.dataset.direction === 'down') {
                const last = track.lastElementChild;
                if (last) last.remove();
            }

            track.dataset.direction = '';
        });
    });
}

function rebuildUpNextTrack() {
    if (!upNextState.track || !upNextState.viewport || upNextState.originalCount === 0) return;

    const track = upNextState.track;

    // Ensure we have at least one item to measure
    if (track.children.length === 0) {
        track.appendChild(upNextState.templates[upNextState.headIndex].cloneNode(true));
    }

    const first = track.children[0];
    const itemHeight = first ? first.getBoundingClientRect().height : 0;
    if (!itemHeight) return;

    // Include margins because cards use spacing (margin) between items.
    const styles = first ? window.getComputedStyle(first) : null;
    const marginTop = styles ? parseFloat(styles.marginTop) || 0 : 0;
    const marginBottom = styles ? parseFloat(styles.marginBottom) || 0 : 0;

    upNextState.itemHeight = Math.round(itemHeight + marginTop + marginBottom);

    const viewportHeight = upNextState.viewport.getBoundingClientRect().height;
    const needed = Math.max(3, Math.ceil(viewportHeight / upNextState.itemHeight) + 2);
    upNextState.visibleCount = needed;

    // Rebuild so the top item is always the current hero
    track.classList.remove('animating');
    track.style.transform = 'translate3d(0, 0px, 0)';
    track.dataset.direction = '';
    track.innerHTML = '';

    for (let i = 0; i < needed; i++) {
        const idx = (upNextState.headIndex + i) % upNextState.originalCount;
        track.appendChild(upNextState.templates[idx].cloneNode(true));
    }
}

function updateUpNextForHeroChange(previousIndex, nextIndex, direction) {
    if (!upNextState.isReady || !upNextState.track) return;
    if (upNextState.isAnimating) return;

    // Keep the data model aligned with hero
    if (direction === 1) {
        upNextState.headIndex = (previousIndex + 1) % upNextState.originalCount;
    } else {
        upNextState.headIndex = (previousIndex - 1 + upNextState.originalCount) % upNextState.originalCount;
    }

    // Safety: ensure correct head when wrapping/jump happens
    upNextState.headIndex = nextIndex;

    // If we can't animate yet, just rebuild.
    if (!upNextState.itemHeight || !upNextState.visibleCount) {
        rebuildUpNextTrack();
        return;
    }

    const track = upNextState.track;
    const h = upNextState.itemHeight;

    if (direction === 1) {
        // Animate up: next item becomes the top item
        upNextState.isAnimating = true;
        track.dataset.direction = 'up';
        track.classList.add('animating');
        track.style.transform = `translate3d(0, ${-h}px, 0)`;
    } else {
        // Animate down: prepend the previous item, then slide down to reveal it
        upNextState.isAnimating = true;
        track.dataset.direction = 'down';

        const prependIndex = upNextState.headIndex;
        track.insertBefore(upNextState.templates[prependIndex].cloneNode(true), track.firstElementChild);

        track.classList.remove('animating');
        track.style.transform = `translate3d(0, ${-h}px, 0)`;
        void track.offsetHeight;
        track.classList.add('animating');
        track.style.transform = 'translate3d(0, 0px, 0)';
    }
}

// ===== Navbar Sticky Functionality =====
function initializeNavbar() {
    const navbar = document.getElementById('mainNavbar');
    if (!navbar) return;

    let lastScroll = 0;

    window.addEventListener('scroll', function () {
        const currentScroll = window.pageYOffset;

        if (currentScroll > 100) {
            navbar.classList.add('scrolled');
        } else {
            navbar.classList.remove('scrolled');
        }

        lastScroll = currentScroll;
    });

    // Smooth scroll for anchor links
    document.querySelectorAll('a[href^="#"]').forEach(anchor => {
        anchor.addEventListener('click', function (e) {
            const href = this.getAttribute('href');
            if (href === '#' || href === '#home') {
                e.preventDefault();
                window.scrollTo({
                    top: 0,
                    behavior: 'smooth'
                });
            } else if (href.startsWith('#')) {
                const target = document.querySelector(href);
                if (target) {
                    e.preventDefault();
                    const offsetTop = target.offsetTop - 70; // Account for navbar height
                    window.scrollTo({
                        top: offsetTop,
                        behavior: 'smooth'
                    });
                }
            }
        });
    });
}

// ===== Trailer Page Functionality =====
function openTrailerPage(movieTitle, posterUrl) {
    // Redirect to trailer.html with params
    const url = `trailer.html?title=${encodeURIComponent(movieTitle)}&poster=${encodeURIComponent(posterUrl)}`;
    window.location.href = url;
}

function closeTrailerPage() {
    window.location.href = 'index.html';
}

// Function to load data on the trailer.html page
function loadTrailerData(movieTitle, posterUrl) {
    const trailerTitle = document.getElementById('trailerTitle');
    const trailerPoster = document.getElementById('trailerPoster');
    const trailerDescription = document.getElementById('trailerDescription');
    const trailerGenres = document.getElementById('trailerGenres');
    const videoTitleOverlay = document.getElementById('videoTitleOverlay');
    const trailerVideoDiv = document.getElementById('trailerVideo');

    // Movie data with year and genres
    const movieData = {
        'The Dark Knight': {
            year: 2008,
            genres: 'Action, Crime, Drama',
            description: 'When the menace known as the Joker wreaks havoc and chaos on the people of Gotham, Batman must accept one of the greatest psychological and physical tests of his ability to fight injustice.'
        },
        'Inception': {
            year: 2010,
            genres: 'Action, Sci-Fi, Thriller',
            description: 'A skilled thief is given a chance at redemption if he can accomplish the impossible task of inception: planting an idea in someone\'s mind.'
        },
        'Interstellar': {
            year: 2014,
            genres: 'Adventure, Drama, Sci-Fi',
            description: 'A team of explorers travel through a wormhole in space in an attempt to ensure humanity\'s survival.'
        },
        'The Matrix': {
            year: 1999,
            genres: 'Action, Sci-Fi',
            description: 'A computer hacker learns from mysterious rebels about the true nature of his reality and his role in the war against its controllers.'
        },
        'Blade Runner': {
            year: 1982,
            genres: 'Sci-Fi, Thriller',
            description: 'A blade runner must pursue and terminate four replicants who stole a ship in space and have returned to Earth to find their creator.'
        },
        'Smile 2': {
            year: 2024,
            genres: 'Horror, Mystery, Thriller',
            description: 'About to embark on a new world tour, global pop sensation Skye Riley begins experiencing increasingly terrifying and inexplicable events.'
        },
        '2001: A Space Odyssey': {
            year: 1968,
            genres: 'Sci-Fi, Adventure',
            description: 'After discovering a mysterious artifact buried beneath the Lunar surface, mankind sets off on a quest to find its origins with help from intelligent supercomputer H.A.L. 9000.'
        },
        'City of God': {
            year: 2002,
            genres: 'Crime, Drama',
            description: 'In the slums of Rio, two kids\' paths diverge as one struggles to become a photographer and the other a kingpin.'
        },
        'Dune': {
            year: 2021,
            genres: 'Action, Adventure, Sci-Fi',
            description: 'Paul Atreides leads a rebellion to restore his family\'s reign over the desert planet Arrakis.'
        }
    };

    const data = movieData[movieTitle] || {
        year: 2026,
        genres: 'Action, Thriller',
        description: 'A captivating cinematic experience that will keep you on the edge of your seat. This film combines stunning visuals with an engaging storyline that has captivated audiences worldwide.'
    };

    // Update video title overlay
    if (videoTitleOverlay) {
        videoTitleOverlay.textContent = movieTitle.toUpperCase();
    }

    // Update video background
    if (trailerVideoDiv && posterUrl) {
        trailerVideoDiv.style.backgroundImage = `url('${posterUrl.replace('w=400&h=600', 'w=1920&h=1080')}')`;
        trailerVideoDiv.style.backgroundSize = 'cover';
        trailerVideoDiv.style.backgroundPosition = 'center';
    }

    // Update sidebar title with year
    if (trailerTitle) {
        trailerTitle.textContent = `${movieTitle} (${data.year})`;
    }

    // Update genres
    if (trailerGenres) {
        trailerGenres.textContent = data.genres;
    }

    // Update poster
    if (trailerPoster) {
        trailerPoster.src = posterUrl;
        trailerPoster.alt = movieTitle + ' Poster';
    }

    // Update description
    if (trailerDescription) {
        trailerDescription.textContent = data.description;
    }

    // Setup Next/Prev Navigation
    setupTrailerNavigation(movieTitle);
}

function setupTrailerNavigation(currentTitle) {
    const prevBtn = document.getElementById('prevTrailerBtn');
    const nextBtn = document.getElementById('nextTrailerBtn');

    // Get all movie titles
    const movieData = {
        'The Dark Knight': {
            thumb: 'https://image.tmdb.org/t/p/original/dqK9Hag1054tghRQSqLSfrkvQnA.jpg'
        },
        'Inception': {
            thumb: 'https://image.tmdb.org/t/p/original/8ZTVqvKDQ8emSGUEMjsS4yHAwrp.jpg'
        },
        'Interstellar': {
            thumb: 'https://www.indiewire.com/wp-content/uploads/2014/12/interstellar-tesseract.jpg'
        },
        'The Matrix': {
            thumb: 'https://static0.cbrimages.com/wordpress/wp-content/uploads/2025/07/carrie-anne-moss-as-trinity-and-keanu-reeves-as-neo-in-the-matrix-1999.jpeg'
        },
        'Blade Runner': {
            thumb: 'https://image.tmdb.org/t/p/original/63N9uy8nd9j7Eog2axPQ8lbr3Wj.jpg'
        },
        'Smile 2': {
            thumb: 'https://www.koimoi.com/wp-content/new-galleries/2024/10/does-smile-2-have-a-post-credit-scene-01.jpg'
        },
        '2001: A Space Odyssey': {
            thumb: 'https://i.vimeocdn.com/video/1399813341-2375b594cfdab6ff1d23d3dbfa0407d3e62967de46db1070f85a22bf8649a280-d?f=webp'
        },
        'City of God': {
            thumb: 'https://images.mubicdn.net/images/film/160/cache-47678-1745490954/image-w1280.jpg?size=800x'
        },
        'Dune': {
            thumb: 'https://image.tmdb.org/t/p/original/d5NXSklXo0qyLXU939pJJ8TpESW.jpg'
        }
    };

    const titles = Object.keys(movieData);
    const currentIndex = titles.indexOf(currentTitle);

    // Calculate Next and Prev indices (circular)
    let nextIndex = currentIndex + 1;
    if (nextIndex >= titles.length) nextIndex = 0;

    let prevIndex = currentIndex - 1;
    if (prevIndex < 0) prevIndex = titles.length - 1;

    const nextTitle = titles[nextIndex];
    const prevTitle = titles[prevIndex];

    // Determine posters (using the thumb data from above for consistency, or reusing the logic)
    // Ideally, we should unify the data source. For now, let's just use the movieData thumbnails which match the hero slider.
    const getPoster = (title) => movieData[title].thumb;

    if (nextBtn) {
        nextBtn.onclick = () => openTrailerPage(nextTitle, getPoster(nextTitle));
    }

    if (prevBtn) {
        prevBtn.onclick = () => openTrailerPage(prevTitle, getPoster(prevTitle));
    }
}

// Close trailer page on Escape key
document.addEventListener('keydown', function (e) {
    if (e.key === 'Escape') {
        closeTrailerPage();
    }
});

// ===== Movie Sliders Functionality =====
function initializeMovieSliders() {
    // Set initial positions
    updateMovieSliderPosition('current');
    updateMovieSliderPosition('coming');
    updateMovieSliderPosition('top');

    // Auto-slide removed per user request

    const currentSlider = document.getElementById('currentMoviesSlider');
    const comingSlider = document.getElementById('comingMoviesSlider');
    const topSlider = document.getElementById('topMoviesSlider');

    if (currentSlider) {
        currentSlider.addEventListener('scroll', () => {
            requestAnimationFrame(() => updateMovieSliderPosition('current'));
        }, { passive: true });
    }
    if (comingSlider) {
        comingSlider.addEventListener('scroll', () => {
            requestAnimationFrame(() => updateMovieSliderPosition('coming'));
        }, { passive: true });
    }
    if (topSlider) {
        topSlider.addEventListener('scroll', () => {
            requestAnimationFrame(() => updateMovieSliderPosition('top'));
        }, { passive: true });
    }
}

// Auto-slide functions removed

function slideMovies(sliderType, direction, isAuto = false) {
    const metrics = getMovieSliderMetrics(sliderType);
    if (!metrics) return;

    // Scroll by the visible width of the container
    const scrollAmount = metrics.slider.clientWidth;
    const currentScroll = metrics.slider.scrollLeft;
    let targetScroll = currentScroll + (scrollAmount * direction);

    // Clamp values
    targetScroll = Math.max(0, Math.min(targetScroll, metrics.maxScrollLeft));

    // Smooth Animation (Slower)
    animateScrollLeft(metrics.slider, targetScroll, 800);

    // Keep old index state in sync (approximate)
    currentMoviesPosition[sliderType] = Math.round(targetScroll / metrics.step);

    // Update buttons after a delay to match animation or immediately if preferred
    // Using requestAnimationFrame to check periodically or just simple timeout
    setTimeout(() => updateMovieSliderPosition(sliderType), 520);

    // Restart auto-slide timer only after manual interaction
    /* if (!isAuto) {
        startMovieAutoSlide(sliderType);
    } */
}

function updateMovieSliderPosition(sliderType) {
    const metrics = getMovieSliderMetrics(sliderType);
    if (!metrics) return;

    const slider = metrics.slider;
    const left = slider.scrollLeft;
    const maxScroll = slider.scrollWidth - slider.clientWidth;

    // Tolerance for float calculation
    const atStart = left <= 5;
    const atEnd = left >= (maxScroll - 5);

    // Update button states
    const container = slider.parentElement;
    const prevBtn = container.querySelector('.prev-btn');
    const nextBtn = container.querySelector('.next-btn');

    if (prevBtn) {
        // "yoxa cixsin" - disappear completely
        prevBtn.style.display = atStart ? 'none' : 'flex';
    }

    if (nextBtn) {
        nextBtn.style.display = atEnd ? 'none' : 'flex';
    }
}

// Handle window resize for movie sliders
window.addEventListener('resize', function () {
    updateMovieSliderPosition('current');
    updateMovieSliderPosition('coming');
    updateMovieSliderPosition('top');

    if (upNextState && upNextState.isReady) {
        upNextState.headIndex = currentHeroSlide;
        rebuildUpNextTrack();
    }
});

// ===== Coupon Slider Functionality =====
function initializeCouponSlider() {
    const couponSlides = document.querySelectorAll('.coupon-slide');
    if (couponSlides.length === 0) return;

    // Show first slide
    couponSlides[0].style.display = 'block';

    // Auto-rotate coupons every 4 seconds
    setInterval(() => {
        couponSlides[couponSlideIndex].style.display = 'none';
        couponSlideIndex = (couponSlideIndex + 1) % couponSlides.length;
        couponSlides[couponSlideIndex].style.display = 'block';
    }, 4000);
}

// ===== Sign In Redirect Functionality =====
function redirectToSignIn() {
    // Redirect to the login page
    window.location.href = 'login.html';
}

function toggleWatchlist(movieTitle, button) {
    // For guest users, clicking the plus button redirects to login
    redirectToSignIn();
}

// ===== Smooth Scroll Enhancement =====
document.querySelectorAll('.nav-link').forEach(link => {
    link.addEventListener('click', function (e) {
        const href = this.getAttribute('href');
        if (href && href.startsWith('#')) {
            e.preventDefault();
            const targetId = href.substring(1);
            const targetElement = document.getElementById(targetId);

            if (targetElement) {
                const offsetTop = targetElement.offsetTop - 70;
                window.scrollTo({
                    top: offsetTop,
                    behavior: 'smooth'
                });
            }
        }
    });
});

// ===== Intersection Observer for Animations =====
const observerOptions = {
    threshold: 0.1,
    rootMargin: '0px 0px -50px 0px'
};

const observer = new IntersectionObserver(function (entries) {
    entries.forEach(entry => {
        if (entry.isIntersecting) {
            entry.target.style.opacity = '1';
            entry.target.style.transform = 'translateY(0)';
        }
    });
}, observerOptions);

// Observe elements for scroll animations
document.addEventListener('DOMContentLoaded', function () {
    const animateElements = document.querySelectorAll('.movie-card, .testimonial-card, .mission-card');
    animateElements.forEach(el => {
        el.style.opacity = '0';
        el.style.transform = 'translateY(20px)';
        el.style.transition = 'opacity 0.6s ease, transform 0.6s ease';
        observer.observe(el);
    });
});

// ===== Prevent Default for Restricted Actions =====
document.addEventListener('DOMContentLoaded', function () {
    // Add click handlers for restricted actions
    const restrictedActions = document.querySelectorAll('[onclick*="redirectToSignIn"]');
    restrictedActions.forEach(action => {
        action.addEventListener('click', function (e) {
            // The onclick handler will handle the redirect
            // This is just for additional functionality if needed
        });
    });
});

// ===== Touch Support for Mobile Sliders =====
let touchStartX = 0;
let touchEndX = 0;

document.addEventListener('DOMContentLoaded', function () {
    const heroSlider = document.querySelector('.hero-section');
    if (heroSlider) {
        heroSlider.addEventListener('touchstart', function (e) {
            touchStartX = e.changedTouches[0].screenX;
        });

        heroSlider.addEventListener('touchend', function (e) {
            touchEndX = e.changedTouches[0].screenX;
            handleSwipe();
        });
    }
});

function handleSwipe() {
    const swipeThreshold = 50;
    const diff = touchStartX - touchEndX;

    if (Math.abs(diff) > swipeThreshold) {
        if (diff > 0) {
            // Swipe left - next slide
            changeHeroSlide(1);
        } else {
            // Swipe right - previous slide
            changeHeroSlide(-1);
        }
    }
}

// ===== Lazy Loading for Images =====
if ('IntersectionObserver' in window) {
    const imageObserver = new IntersectionObserver((entries, observer) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                const img = entry.target;
                if (img.dataset.src) {
                    img.src = img.dataset.src;
                    img.removeAttribute('data-src');
                    imageObserver.unobserve(img);
                }
            }
        });
    });

    document.addEventListener('DOMContentLoaded', function () {
        const lazyImages = document.querySelectorAll('img[data-src]');
        lazyImages.forEach(img => imageObserver.observe(img));
    });
}
// ===== Movie Info Modal Functionality =====
function openMovieInfoModal(movieTitle, posterUrl, rating) {
    const modal = document.getElementById('movieInfoModal');
    if (!modal) return;

    // Elements to populate
    const modalPoster = document.getElementById('modalPoster');
    const modalTitle = document.getElementById('modalTitle');
    const modalRatingValue = document.getElementById('modalRatingValue');
    const modalDescription = document.getElementById('modalDescription');
    const modalYear = document.getElementById('modalYear');
    const modalDuration = document.getElementById('modalDuration');

    // Default Data Map (Expanded)
    const movieData = {
        'The Dark Knight': {
            description: 'When the menace known as the Joker wreaks havoc and chaos on the people of Gotham, Batman must accept one of the greatest psychological and physical tests of his ability to fight injustice.',
            year: '2008',
            duration: '2h 32m',
            genres: ['Action', 'Crime', 'Drama']
        },
        'Inception': {
            description: 'A skilled thief who commits corporate espionage by infiltrating the subconscious of his targets is offered a chance to regain his old life as payment for a task considered to be impossible: "inception", the implantation of another person\'s idea into a target\'s subconscious.',
            year: '2010',
            duration: '2h 28m',
            genres: ['Action', 'Adventure', 'Sci-Fi']
        },
        'Interstellar': {
            description: 'Earth\'s future has been riddled by disasters, famines, and droughts. There is only one way to ensure mankind\'s survival: Interstellar travel. A newly discovered wormhole in the far reaches of our solar system allows a team of astronauts to go where no man has gone before.',
            year: '2014',
            duration: '2h 49m',
            genres: ['Adventure', 'Drama', 'Sci-Fi']
        },
        'The Matrix': {
            description: 'Thomas Anderson, a computer programmer, is led to fight an underground war against powerful computers who have constructed his entire reality with a system called the Matrix.',
            year: '1999',
            duration: '2h 16m',
            genres: ['Action', 'Sci-Fi']
        },
        'Blade Runner': {
            description: 'A blade runner must pursue and terminate four replicants who stole a ship in space, and have returned to Earth to find their creator.',
            year: '1982',
            duration: '1h 57m',
            genres: ['Sci-Fi', 'Thriller']
        },
        'Dune': {
            description: 'Paul Atreides, a brilliant and gifted young man born into a great destiny beyond his understanding, must travel to the most dangerous planet in the universe to ensure the future of his family and his people.',
            year: '2021',
            duration: '2h 35m',
            genres: ['Action', 'Adventure', 'Sci-Fi']
        },
        'Caught Stealing': {
            description: 'When his neighbor asks him to take care of his cat, a former baseball prodigy now working as a bartender finds himself in the middle of gangsters without knowing why. He must use all his cunning to survive and understand what is happening.',
            year: '2025',
            duration: '1h 47min',
            genres: ['Action', 'Comedy', 'Crime']
        }
    };

    const data = movieData[movieTitle] || {
        description: 'A cinematic masterpiece that captivates audiences with its stunning visuals and compelling storytelling.',
        year: '2023',
        duration: '2h',
        genres: ['Drama', 'Thriller']
    };

    // Populate Data
    if (modalPoster) modalPoster.src = posterUrl || '';
    if (modalTitle) modalTitle.textContent = movieTitle;
    if (modalRatingValue) modalRatingValue.textContent = (rating || 'N/A') + '/10';
    if (modalDescription) modalDescription.textContent = data.description;
    if (modalYear) modalYear.textContent = data.year;
    if (modalDuration) modalDuration.textContent = data.duration;

    // Update Genres (Simplified for now - strictly speaking should clear and rebuild)
    const genresContainer = document.querySelector('.modal-genres');
    if (genresContainer) {
        genresContainer.innerHTML = ''; // Clear existing
        data.genres.forEach(genre => {
            const span = document.createElement('span');
            span.textContent = genre;
            genresContainer.appendChild(span);
        });
    }

    // Show Modal
    modal.classList.add('open');
    modal.setAttribute('aria-hidden', 'false');
    document.body.style.overflow = 'hidden'; // Prevent background scrolling
}

function handleModalTitleClick() {
    const title = document.getElementById('modalTitle').textContent;
    const poster = document.getElementById('modalPoster').src;
    closeMovieInfoModal();
    openTrailerPage(title, poster);
}

function closeMovieInfoModal() {
    const modal = document.getElementById('movieInfoModal');
    if (modal) {
        modal.classList.remove('open');
        modal.setAttribute('aria-hidden', 'true');
        document.body.style.overflow = '';
    }
}

// Close on Escape key
document.addEventListener('keydown', function (e) {
    if (e.key === 'Escape') {
        closeMovieInfoModal();
    }
});

// Attach event listeners to all info buttons dynamically
document.addEventListener('DOMContentLoaded', function () {
    // We delegate the event or attach to existing buttons
    const attachInfoHandlers = () => {
        const infoButtons = document.querySelectorAll('.btn-card-info');
        infoButtons.forEach(btn => {
            // Remove old listeners to avoid duplicates if re-run
            btn.replaceWith(btn.cloneNode(true));
        });

        // Re-select after replacement
        document.querySelectorAll('.btn-card-info').forEach(btn => {
            btn.addEventListener('click', function (e) {
                e.preventDefault();
                e.stopPropagation();

                // Find parent card to get data
                const card = this.closest('.movie-card');
                if (card) {
                    const title = card.querySelector('h4').textContent;
                    const poster = card.querySelector('.movie-poster img').src;
                    // Extract rating (e.g. "4.5" from text content or calculate)
                    let rating = '8.0';
                    const ratingEl = card.querySelector('.rating');
                    if (ratingEl) rating = ratingEl.textContent.trim();

                    openMovieInfoModal(title, poster, rating);
                }
            });
        });
    };

    // Run initially
    attachInfoHandlers();

    // If you have dynamic sliders that reload content, you might need to re-run attachInfoHandlers()
    // For now, we assume static HTML serves most content or minimal re-renders. 
});
