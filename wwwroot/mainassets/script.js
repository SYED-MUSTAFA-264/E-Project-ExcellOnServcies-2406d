// ===== EXCELLONSERVICES WEBSITE JavaScript (ENHANCED) =====

// DOM Content Loaded
document.addEventListener('DOMContentLoaded', function() {
    // Initialize all features
    initNavigation();
    initScrollAnimations();
    initAnimations();
    initMobileMenu();
    initFormHandling();
    initParticles();
    initSmoothScroll();
});

// ===== NAVIGATION EFFECTS =====
function initNavigation() {
    const navbar = document.getElementById('navbar');
    const navLinks = document.querySelectorAll('.nav-link');
    const sections = document.querySelectorAll('section[id]');
    let isScrolling = false;

    // Remove all active classes first
    function removeAllActive() {
        navLinks.forEach(link => {
            link.classList.remove('active');
        });
    }

    // Click handler for nav links
    navLinks.forEach(link => {
        link.addEventListener('click', function (e) {
            // Remove active from all
            removeAllActive();

            // Add active to clicked link only
            this.classList.add('active');

            // Disable scroll spy temporarily
            isScrolling = true;
            setTimeout(() => {
                isScrolling = false;
            }, 1000);
        });
    });

    // Scroll event handler
    window.addEventListener('scroll', () => {
        const currentScrollY = window.scrollY;

        // Navbar background change
        if (currentScrollY > 50) {
            navbar.classList.add('scrolled');
        } else {
            navbar.classList.remove('scrolled');
        }

        // Skip scroll spy if user just clicked
        if (isScrolling) return;

        // Scroll spy logic
        let current = '';
        let foundSection = false;

        sections.forEach(section => {
            const sectionTop = section.offsetTop;
            const sectionHeight = section.clientHeight;

            if (currentScrollY >= (sectionTop - 200)) {
                current = section.getAttribute('id');
                foundSection = true;
            }
        });

        // Only update if a section is found
        if (foundSection && current) {
            removeAllActive();

            navLinks.forEach(link => {
                const href = link.getAttribute('href');
                if (href === `#${current}`) {
                    link.classList.add('active');
                }
            });
        }
    });

    // Set initial active state (Home by default)
    removeAllActive();
    const homeLink = document.querySelector('.nav-link[href="#home"]');
    if (homeLink) {
        homeLink.classList.add('active');
    }
}


// ===== SCROLL ANIMATIONS (ALL SECTIONS) =====
function initScrollAnimations() {
    const observerOptions = {
        threshold: 0.1,
        rootMargin: '0px 0px -80px 0px'
    };

    const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.classList.add('animate-in');
            }
        });
    }, observerOptions);

    const animatedElements = document.querySelectorAll(`
        .section-title,
        .section-subtitle,
        .service-card,
        .pricing-card,
        .testimonial-card,
        .stat-card,
        .feature-item,
        .contact-method,
        .about-text,
        .about-visual,
        .contact-info,
        .contact-form,
        .form-group
    `);

    animatedElements.forEach(el => {
        observer.observe(el);
    });

    let ticking = false;
    window.addEventListener('scroll', () => {
        if (!ticking) {
            window.requestAnimationFrame(() => {
                const scrolled = window.pageYOffset;
                const hero = document.querySelector('.hero');
                const particles = document.querySelectorAll('.particle');

                if (hero && scrolled < window.innerHeight) {
                    hero.style.transform = `translateY(${scrolled * 0.3}px)`;
                }

                particles.forEach((particle, index) => {
                    const speed = (index + 1) * 0.3;
                    const offset = scrolled * speed;
                    if (offset < 200) {
                        particle.style.transform = `translateY(${offset}px)`;
                    }
                });

                ticking = false;
            });
            ticking = true;
        }
    });
}

// ===== ANIMATIONS =====
function initAnimations() {
    function animateCounters() {
        const counters = document.querySelectorAll('.stat-number');
        let hasRun = false;

        const startCounting = () => {
            if (hasRun) return;
            hasRun = true;

            counters.forEach(counter => {
                const text = counter.textContent;
                const hasPlus = text.includes('+');
                const hasPercent = text.includes('%');
                const hasSlash = text.includes('/');

                let target;
                if (hasSlash) {
                    counter.textContent = text;
                    return;
                }

                target = parseInt(text.replace(/[^\d]/g, ''));
                if (isNaN(target)) return;

                const duration = 2000;
                const steps = 60;
                const increment = target / steps;
                let current = 0;
                let step = 0;

                const updateCounter = () => {
                    if (step < steps) {
                        current += increment;
                        step++;
                        let displayValue = Math.ceil(current);

                        if (hasPercent) {
                            counter.textContent = displayValue + '%';
                        } else if (hasPlus) {
                            counter.textContent = displayValue + '+';
                        } else {
                            counter.textContent = displayValue;
                        }

                        setTimeout(updateCounter, duration / steps);
                    } else {
                        if (hasPercent) {
                            counter.textContent = target + '%';
                        } else if (hasPlus) {
                            counter.textContent = target + '+';
                        } else {
                            counter.textContent = target;
                        }
                    }
                };

                updateCounter();
            });
        };

        const statsObserver = new IntersectionObserver((entries) => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    startCounting();
                }
            });
        }, { threshold: 0.5 });

        const heroStats = document.querySelector('.hero-stats');
        const aboutStats = document.querySelector('.stats-grid');

        if (heroStats) statsObserver.observe(heroStats);
        if (aboutStats) statsObserver.observe(aboutStats);
    }

    animateCounters();
}
// ===== MOBILE MENU (FIXED & IMPROVED) =====
function initMobileMenu() {
    const navToggle = document.getElementById('nav-toggle');
    const navMenu = document.getElementById('nav-menu');
    const body = document.body;
    
    if (navToggle && navMenu) {
        // Toggle menu on click
        navToggle.addEventListener('click', (e) => {
            e.stopPropagation();
            const isActive = navMenu.classList.toggle('active');
            navToggle.classList.toggle('active');
            
            // Prevent body scroll when menu is open
            if (isActive) {
                body.style.overflow = 'hidden';
            } else {
                body.style.overflow = '';
            }
        });
        
        // Close menu when clicking on links
        const navLinks = navMenu.querySelectorAll('.nav-link');
        navLinks.forEach(link => {
            link.addEventListener('click', () => {
                navMenu.classList.remove('active');
                navToggle.classList.remove('active');
                body.style.overflow = '';
            });
        });
        
        // Close menu when clicking outside
        document.addEventListener('click', (e) => {
            if (!navToggle.contains(e.target) && !navMenu.contains(e.target)) {
                if (navMenu.classList.contains('active')) {
                    navMenu.classList.remove('active');
                    navToggle.classList.remove('active');
                    body.style.overflow = '';
                }
            }
        });
        
        // Close menu on window resize
        window.addEventListener('resize', () => {
            if (window.innerWidth > 768) {
                navMenu.classList.remove('active');
                navToggle.classList.remove('active');
                body.style.overflow = '';
            }
        });
    }
}

// ===== FORM HANDLING (IMPROVED) =====
function initFormHandling() {
    const contactForm = document.getElementById('contactForm');
    
    if (contactForm) {
        // Form validation
        const validateEmail = (email) => {
            const re = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
            return re.test(email);
        };
        
        const validatePhone = (phone) => {
            const re = /^[\d\s\-\+\(\)]+$/;
            return phone === '' || re.test(phone);
        };
        
        const showError = (input, message) => {
            const formGroup = input.closest('.form-group');
            formGroup.classList.add('error');
            const errorMsg = formGroup.querySelector('.error-message');
            if (errorMsg) {
                errorMsg.textContent = message;
            }
        };
        
        const clearError = (input) => {
            const formGroup = input.closest('.form-group');
            formGroup.classList.remove('error');
        };
        
        // Real-time validation and focus effects
        const inputs = contactForm.querySelectorAll('input, select, textarea');
        inputs.forEach(input => {
            input.addEventListener('blur', () => {
                validateField(input);
                const formGroup = input.closest('.form-group');
                formGroup.classList.remove('focused');
            });
            
            input.addEventListener('input', () => {
                clearError(input);
                const formGroup = input.closest('.form-group');
                if (input.value) {
                    formGroup.classList.add('filled');
                } else {
                    formGroup.classList.remove('filled');
                }
            });
            
            input.addEventListener('focus', () => {
                const formGroup = input.closest('.form-group');
                formGroup.classList.add('focused');
            });
        });
        
        const validateField = (input) => {
            const value = input.value.trim();
            
            if (input.hasAttribute('required') && !value) {
                showError(input, 'This field is required');
                return false;
            }
            
            if (input.type === 'email' && value && !validateEmail(value)) {
                showError(input, 'Please enter a valid email address');
                return false;
            }
            
            if (input.type === 'tel' && value && !validatePhone(value)) {
                showError(input, 'Please enter a valid phone number');
                return false;
            }
            
            if (input.tagName === 'SELECT' && value === '') {
                showError(input, 'Please select an option');
                return false;
            }
            
            clearError(input);
            return true;
        };
        
        // Form submission with animation
        contactForm.addEventListener('submit', (e) => {
            e.preventDefault();
            
            let isValid = true;
            const formInputs = contactForm.querySelectorAll('input, select, textarea');
            
            formInputs.forEach(input => {
                if (!validateField(input)) {
                    isValid = false;
                }
            });
            
            if (!isValid) {
                showNotification('Please fix the errors in the form', 'error');
                // Scroll to first error
                const firstError = contactForm.querySelector('.form-group.error');
                if (firstError) {
                    firstError.scrollIntoView({ behavior: 'smooth', block: 'center' });
                }
                return;
            }
            
            // Show loading state
            const submitBtn = contactForm.querySelector('button[type="submit"]');
            const buttonText = submitBtn.querySelector('.button-text');
            const buttonLoader = submitBtn.querySelector('.button-loader');
            
            submitBtn.disabled = true;
            buttonText.style.display = 'none';
            buttonLoader.style.display = 'inline-flex';
            
            // Simulate form submission (replace with actual API call)
            setTimeout(() => {
                // Reset button state
                submitBtn.disabled = false;
                buttonText.style.display = 'inline';
                buttonLoader.style.display = 'none';
                
                // Show success message
                showNotification('Thank you! We\'ll get back to you soon.', 'success');
                
                // Reset form with animation
                contactForm.reset();
                formInputs.forEach(input => {
                    const formGroup = input.closest('.form-group');
                    formGroup.classList.remove('filled', 'focused', 'error');
                });
                
                // Scroll to top of form
                contactForm.scrollIntoView({ behavior: 'smooth', block: 'center' });
            }, 2000);
        });
    }
}

// ===== PARTICLE SYSTEM =====
function initParticles() {
    const particleContainer = document.querySelector('.floating-particles');
    
    if (particleContainer && window.innerWidth > 768) {
        // Create additional particles dynamically
        for (let i = 0; i < 15; i++) {
            const particle = document.createElement('div');
            particle.className = 'particle';
            particle.style.top = Math.random() * 100 + '%';
            particle.style.left = Math.random() * 100 + '%';
            particle.style.animationDelay = Math.random() * 6 + 's';
            particle.style.animationDuration = (Math.random() * 3 + 3) + 's';
            particle.style.width = (Math.random() * 3 + 2) + 'px';
            particle.style.height = particle.style.width;
            
            particleContainer.appendChild(particle);
        }
        
        // Mouse interaction with particles (debounced)
        let mouseX = 0;
        let mouseY = 0;
        let isMoving = false;
        
        document.addEventListener('mousemove', (e) => {
            mouseX = e.clientX;
            mouseY = e.clientY;
            
            if (!isMoving) {
                isMoving = true;
                requestAnimationFrame(updateParticles);
            }
        });
        
        function updateParticles() {
            const particles = document.querySelectorAll('.particle');
            
            particles.forEach(particle => {
                const rect = particle.getBoundingClientRect();
                const particleX = rect.left + rect.width / 2;
                const particleY = rect.top + rect.height / 2;
                
                const deltaX = mouseX - particleX;
                const deltaY = mouseY - particleY;
                const distance = Math.sqrt(deltaX * deltaX + deltaY * deltaY);
                
                if (distance < 150) {
                    const force = (150 - distance) / 150;
                    const angle = Math.atan2(deltaY, deltaX);
                    const moveX = -Math.cos(angle) * force * 30;
                    const moveY = -Math.sin(angle) * force * 30;
                    
                    particle.style.transform = `translate(${moveX}px, ${moveY}px)`;
                } else {
                    particle.style.transform = 'translate(0, 0)';
                }
            });
            
            isMoving = false;
        }
    }
}

// ===== SMOOTH SCROLLING =====
function initSmoothScroll() {
    const links = document.querySelectorAll('a[href^="#"]');
    
    links.forEach(link => {
        link.addEventListener('click', (e) => {
            const targetId = link.getAttribute('href');
            
            // Skip if href is just "#"
            if (targetId === '#') return;
            
            e.preventDefault();
            
            const targetSection = document.querySelector(targetId);
            
            if (targetSection) {
                const navbarHeight = document.querySelector('.navbar').offsetHeight;
                const targetPosition = targetSection.offsetTop - navbarHeight - 20;
                
                window.scrollTo({
                    top: targetPosition,
                    behavior: 'smooth'
                });
                
                // Close mobile menu if open
                const navMenu = document.getElementById('nav-menu');
                const navToggle = document.getElementById('nav-toggle');
                if (navMenu && navMenu.classList.contains('active')) {
                    navMenu.classList.remove('active');
                    navToggle.classList.remove('active');
                    document.body.style.overflow = '';
                }
            }
        });
    });
}

// ===== UTILITY FUNCTIONS =====

// Notification system (improved)
function showNotification(message, type = 'info') {
    // Remove existing notification
    const existingNotification = document.querySelector('.notification');
    if (existingNotification) {
        existingNotification.remove();
    }
    
    const notification = document.createElement('div');
    notification.className = `notification notification-${type}`;
    notification.textContent = message;
    
    // Styles
    Object.assign(notification.style, {
        position: 'fixed',
        top: '100px',
        right: '20px',
        padding: '16px 24px',
        borderRadius: '12px',
        color: '#fff',
        fontWeight: '600',
        zIndex: '9999',
        transform: 'translateX(400px)',
        transition: 'transform 0.4s cubic-bezier(0.68, -0.55, 0.265, 1.55)',
        backgroundColor: type === 'success' ? '#28A745' : 
                        type === 'error' ? '#DC3545' : '#0D6EFF',
        boxShadow: '0 10px 40px rgba(0, 0, 0, 0.3)',
        maxWidth: '300px',
        wordWrap: 'break-word'
    });
    
    document.body.appendChild(notification);
    
    // Animate in
    setTimeout(() => {
        notification.style.transform = 'translateX(0)';
    }, 100);
    
    // Animate out and remove
    setTimeout(() => {
        notification.style.transform = 'translateX(400px)';
        setTimeout(() => {
            if (notification.parentElement) {
                document.body.removeChild(notification);
            }
        }, 400);
    }, 4000);
}

// Debounce function for performance
function debounce(func, wait) {
    let timeout;
    return function executedFunction(...args) {
        const later = () => {
            clearTimeout(timeout);
            func(...args);
        };
        clearTimeout(timeout);
        timeout = setTimeout(later, wait);
    };
}

// Throttle function for scroll events
function throttle(func, limit) {
    let inThrottle;
    return function() {
        const args = arguments;
        const context = this;
        if (!inThrottle) {
            func.apply(context, args);
            inThrottle = true;
            setTimeout(() => inThrottle = false, limit);
        }
    }
}

// ===== ACCESSIBILITY ENHANCEMENTS =====

// Keyboard navigation
document.addEventListener('keydown', (e) => {
    if (e.key === 'Escape') {
        // Close mobile menu
        const navMenu = document.getElementById('nav-menu');
        const navToggle = document.getElementById('nav-toggle');
        if (navMenu && navMenu.classList.contains('active')) {
            navMenu.classList.remove('active');
            navToggle.classList.remove('active');
            document.body.style.overflow = '';
        }
    }
});

// Focus visible for better accessibility
document.addEventListener('keydown', (e) => {
    if (e.key === 'Tab') {
        document.body.classList.add('keyboard-navigation');
    }
});

document.addEventListener('mousedown', () => {
    document.body.classList.remove('keyboard-navigation');
});

// ===== BUTTON ENHANCEMENTS =====
// Add ripple effect to all buttons
document.querySelectorAll('button, .cta-primary, .cta-secondary, .service-cta, .pricing-cta').forEach(button => {
    button.addEventListener('click', function(e) {
        const ripple = document.createElement('span');
        const rect = this.getBoundingClientRect();
        const size = Math.max(rect.width, rect.height);
        const x = e.clientX - rect.left - size / 2;
        const y = e.clientY - rect.top - size / 2;
        
        ripple.style.width = ripple.style.height = size + 'px';
        ripple.style.left = x + 'px';
        ripple.style.top = y + 'px';
        ripple.classList.add('ripple-effect');
        
        Object.assign(ripple.style, {
            position: 'absolute',
            borderRadius: '50%',
            background: 'rgba(255, 255, 255, 0.5)',
            transform: 'scale(0)',
            animation: 'ripple-animation 0.6s ease-out',
            pointerEvents: 'none'
        });
        
        this.style.position = 'relative';
        this.style.overflow = 'hidden';
        this.appendChild(ripple);
        
        setTimeout(() => {
            ripple.remove();
        }, 600);
    });
});

// Add ripple animation
const style = document.createElement('style');
style.textContent = `
    @keyframes ripple-animation {
        to {
            transform: scale(4);
            opacity: 0;
        }
    }
    
    .keyboard-navigation *:focus {
        outline: 2px solid #0D6EFF !important;
        outline-offset: 2px !important;
    }
`;
document.head.appendChild(style);

// ===== ERROR HANDLING =====
window.addEventListener('error', (e) => {
    console.error('JavaScript error:', e.error);
});

// ===== PERFORMANCE MONITORING =====
window.addEventListener('load', () => {
    // Log page load time
    if (window.performance) {
        const perfData = window.performance.timing;
        const pageLoadTime = perfData.loadEventEnd - perfData.navigationStart;
        console.log(`✅ Page loaded in ${pageLoadTime}ms`);
    }
});

// ===== CONSOLE BRANDING =====
console.log('%c🚀 ExcellOnServices', 'color: #0D6EFF; font-size: 24px; font-weight: bold;');
console.log('%cWebsite enhanced with smooth animations', 'color: #A3A3A3; font-size: 12px;');

// ===== INITIALIZATION COMPLETE =====
console.log('✅ ExcellOnServices website initialized successfully!');
console.log('📊 All animations active and responsive!');
