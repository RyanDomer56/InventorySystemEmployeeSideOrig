<%@ Page Title="Home" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="InventorySystem._Default" Async="true" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="hero-section">
        <div class="container">
            <div class="row align-items-center min-vh-100">
                <div class="col-lg-6">
                    <div class="hero-content animate-slide-in-left">
                        <h1 class="hero-title">
                            Welcome to <span class="brand-text">SheEssentials</span>
                        </h1>
                        <p class="hero-subtitle">
                            Your premier beauty product inventory management system
                        </p>
                        <p class="hero-description">
                            Streamline your beauty business with our elegant and powerful inventory solution. 
                            Scan barcodes, track stock levels, and manage your products with style.
                        </p>
                        <div class="hero-buttons">
                            <asp:Button ID="btnGetStarted" runat="server" Text="Get Started" 
                                       CssClass="btn btn-primary btn-lg me-3 pulse-animation" 
                                       OnClick="btnGetStarted_Click" />
                            <asp:Button ID="btnLearnMore" runat="server" Text="Learn More" 
                                       CssClass="btn btn-outline-primary btn-lg" 
                                       OnClick="btnLearnMore_Click" />
                        </div>
                    </div>
                </div>
                <div class="col-lg-6">
                    <div class="hero-image animate-slide-in-right">
                        <div class="floating-cards">
                            <div class="floating-card card-1">
                                <i class="fas fa-barcode"></i>
                                <span>Barcode Scanner</span>
                            </div>
                            <div class="floating-card card-2">
                                <i class="fas fa-chart-line"></i>
                                <span>Real-time Analytics</span>
                            </div>
                            <div class="floating-card card-3">
                                <i class="fas fa-heart"></i>
                                <span>Beauty Products</span>
                            </div>
                            <div class="floating-card card-4">
                                <i class="fas fa-mobile-alt"></i>
                                <span>Mobile Friendly</span>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="features-section">
        <div class="container">
            <div class="row">
                <div class="col-12 text-center mb-5">
                    <h2 class="section-title animate-fade-in-up">
                        Why Choose SheEssentials?
                    </h2>
                    <p class="section-subtitle animate-fade-in-up" style="animation-delay: 0.2s;">
                        Discover the features that make managing your beauty inventory a breeze
                    </p>
                </div>
            </div>
            
            <div class="row">
                <div class="col-md-4 mb-4">
                    <div class="feature-card animate-fade-in-up" style="animation-delay: 0.1s;">
                        <div class="feature-icon">
                            <i class="fas fa-qrcode"></i>
                        </div>
                        <h4>Smart Barcode Scanning</h4>
                        <p>Quickly scan or type SKU codes to instantly access product information and update inventory levels.</p>
                    </div>
                </div>
                
                <div class="col-md-4 mb-4">
                    <div class="feature-card animate-fade-in-up" style="animation-delay: 0.2s;">
                        <div class="feature-icon">
                            <i class="fas fa-tachometer-alt"></i>
                        </div>
                        <h4>Real-time Dashboard</h4>
                        <p>Monitor your inventory levels, track low stock items, and get insights at a glance with our beautiful dashboard.</p>
                    </div>
                </div>
                
                <div class="col-md-4 mb-4">
                    <div class="feature-card animate-fade-in-up" style="animation-delay: 0.3s;">
                        <div class="feature-icon">
                            <i class="fas fa-palette"></i>
                        </div>
                        <h4>Beauty-Focused Design</h4>
                        <p>Designed specifically for beauty products with elegant pink themes and intuitive user experience.</p>
                    </div>
                </div>
            </div>
            
            <div class="row mt-4">
                <div class="col-md-4 mb-4">
                    <div class="feature-card animate-fade-in-up" style="animation-delay: 0.4s;">
                        <div class="feature-icon">
                            <i class="fas fa-cloud"></i>
                        </div>
                        <h4>Cloud Storage</h4>
                        <p>Your data is safely stored in MongoDB Atlas cloud, ensuring reliability and accessibility from anywhere.</p>
                    </div>
                </div>
                
                <div class="col-md-4 mb-4">
                    <div class="feature-card animate-fade-in-up" style="animation-delay: 0.5s;">
                        <div class="feature-icon">
                            <i class="fas fa-users"></i>
                        </div>
                        <h4>Multi-User Support</h4>
                        <p>Support for multiple employees with secure login system and role-based access control.</p>
                    </div>
                </div>
                
                <div class="col-md-4 mb-4">
                    <div class="feature-card animate-fade-in-up" style="animation-delay: 0.6s;">
                        <div class="feature-icon">
                            <i class="fas fa-mobile-alt"></i>
                        </div>
                        <h4>Mobile Responsive</h4>
                        <p>Works perfectly on all devices - desktop, tablet, and mobile for inventory management on the go.</p>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="stats-section">
        <div class="container">
            <div class="row">
                <div class="col-12 text-center mb-5">
                    <h2 class="section-title text-white animate-fade-in-up">
                        System Statistics
                    </h2>
                </div>
            </div>
            
            <div class="row text-center">
                <div class="col-md-3 mb-4">
                    <div class="stat-card animate-bounce-in" style="animation-delay: 0.1s;">
                        <div class="stat-number" data-target="<asp:Literal ID='litTotalProducts' runat='server'>0</asp:Literal>">0</div>
                        <div class="stat-label">Total Products</div>
                    </div>
                </div>
                
                <div class="col-md-3 mb-4">
                    <div class="stat-card animate-bounce-in" style="animation-delay: 0.2s;">
                        <div class="stat-number" data-target="<asp:Literal ID='litActiveUsers' runat='server'>5</asp:Literal>">0</div>
                        <div class="stat-label">Active Users</div>
                    </div>
                </div>
                
                <div class="col-md-3 mb-4">
                    <div class="stat-card animate-bounce-in" style="animation-delay: 0.3s;">
                        <div class="stat-number" data-target="<asp:Literal ID='litScansToday' runat='server'>127</asp:Literal>">0</div>
                        <div class="stat-label">Scans Today</div>
                    </div>
                </div>
                
                <div class="col-md-3 mb-4">
                    <div class="stat-card animate-bounce-in" style="animation-delay: 0.4s;">
                        <div class="stat-number" data-target="<asp:Literal ID='litUptime' runat='server'>99</asp:Literal>">0</div>
                        <div class="stat-label">% Uptime</div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <style>
        :root {
            --primary-pink: #E91E63;
            --light-pink: #FCE4EC;
            --dark-pink: #AD1457;
            --accent-pink: #F8BBD9;
            --gradient-pink: linear-gradient(135deg, #E91E63 0%, #F8BBD9 100%);
            --text-dark: #2C3E50;
            --text-light: #FFFFFF;
            --shadow: 0 4px 20px rgba(233, 30, 99, 0.15);
            --border-radius: 12px;
        }

        /* Hero Section */
        .hero-section {
            background: linear-gradient(135deg, #FCE4EC 0%, #F8BBD9 50%, #E1BEE7 100%);
            min-height: 100vh;
            position: relative;
            overflow: hidden;
        }

        .hero-title {
            font-size: 3.5rem;
            font-weight: 700;
            color: var(--text-dark);
            margin-bottom: 1rem;
            line-height: 1.2;
        }

        .brand-text {
            background: var(--gradient-pink);
            -webkit-background-clip: text;
            -webkit-text-fill-color: transparent;
            background-clip: text;
            display: inline-block;
        }

        .hero-subtitle {
            font-size: 1.5rem;
            font-weight: 500;
            color: var(--primary-pink);
            margin-bottom: 1.5rem;
        }

        .hero-description {
            font-size: 1.1rem;
            color: var(--text-dark);
            margin-bottom: 2rem;
            line-height: 1.6;
        }

        .hero-buttons {
            margin-top: 2rem;
        }

        /* Floating Cards Animation */
        .floating-cards {
            position: relative;
            height: 400px;
            width: 100%;
        }

        .floating-card {
            position: absolute;
            background: white;
            border-radius: var(--border-radius);
            padding: 1.5rem;
            box-shadow: var(--shadow);
            display: flex;
            flex-direction: column;
            align-items: center;
            text-align: center;
            min-width: 150px;
            animation: float 6s ease-in-out infinite;
        }

        .floating-card i {
            font-size: 2rem;
            color: var(--primary-pink);
            margin-bottom: 0.5rem;
        }

        .floating-card span {
            font-weight: 500;
            color: var(--text-dark);
            font-size: 0.9rem;
        }

        .card-1 {
            top: 10%;
            left: 10%;
            animation-delay: 0s;
        }

        .card-2 {
            top: 5%;
            right: 15%;
            animation-delay: 1.5s;
        }

        .card-3 {
            bottom: 30%;
            left: 5%;
            animation-delay: 3s;
        }

        .card-4 {
            bottom: 10%;
            right: 10%;
            animation-delay: 4.5s;
        }

        /* Features Section */
        .features-section {
            padding: 5rem 0;
            background: white;
        }

        .section-title {
            font-size: 2.5rem;
            font-weight: 700;
            color: var(--text-dark);
            margin-bottom: 1rem;
        }

        .section-subtitle {
            font-size: 1.2rem;
            color: #6c757d;
            margin-bottom: 3rem;
        }

        .feature-card {
            background: white;
            border-radius: var(--border-radius);
            padding: 2rem;
            text-align: center;
            box-shadow: var(--shadow);
            transition: all 0.3s ease;
            height: 100%;
            border: 2px solid transparent;
        }

        .feature-card:hover {
            transform: translateY(-10px);
            border-color: var(--primary-pink);
            box-shadow: 0 8px 30px rgba(233, 30, 99, 0.25);
        }

        .feature-icon {
            width: 80px;
            height: 80px;
            border-radius: 50%;
            background: var(--gradient-pink);
            display: flex;
            align-items: center;
            justify-content: center;
            margin: 0 auto 1.5rem;
            color: white;
            font-size: 2rem;
        }

        .feature-card h4 {
            color: var(--text-dark);
            font-weight: 600;
            margin-bottom: 1rem;
        }

        .feature-card p {
            color: #6c757d;
            line-height: 1.6;
        }

        /* Stats Section */
        .stats-section {
            background: var(--gradient-pink);
            padding: 4rem 0;
            color: white;
        }

        .stat-card {
            text-align: center;
            padding: 1rem;
        }

        .stat-number {
            font-size: 3rem;
            font-weight: 700;
            color: white;
            margin-bottom: 0.5rem;
        }

        .stat-label {
            font-size: 1.1rem;
            font-weight: 500;
            color: rgba(255, 255, 255, 0.9);
        }

        /* Animations */
        @keyframes float {
            0%, 100% { transform: translateY(0px); }
            50% { transform: translateY(-20px); }
        }

        @keyframes fadeInUp {
            from {
                opacity: 0;
                transform: translateY(30px);
            }
            to {
                opacity: 1;
                transform: translateY(0);
            }
        }

        @keyframes slideInLeft {
            from {
                opacity: 0;
                transform: translateX(-50px);
            }
            to {
                opacity: 1;
                transform: translateX(0);
            }
        }

        @keyframes slideInRight {
            from {
                opacity: 0;
                transform: translateX(50px);
            }
            to {
                opacity: 1;
                transform: translateX(0);
            }
        }

        @keyframes bounceIn {
            0% {
                opacity: 0;
                transform: scale(0.3);
            }
            50% {
                transform: scale(1.05);
            }
            70% {
                transform: scale(0.9);
            }
            100% {
                opacity: 1;
                transform: scale(1);
            }
        }

        @keyframes pulse {
            0% {
                transform: scale(1);
                box-shadow: 0 0 0 0 rgba(233, 30, 99, 0.7);
            }
            70% {
                transform: scale(1.05);
                box-shadow: 0 0 0 10px rgba(233, 30, 99, 0);
            }
            100% {
                transform: scale(1);
                box-shadow: 0 0 0 0 rgba(233, 30, 99, 0);
            }
        }

        /* Animation Classes */
        .animate-fade-in-up {
            animation: fadeInUp 0.8s ease-out forwards;
            opacity: 0;
        }

        .animate-slide-in-left {
            animation: slideInLeft 0.8s ease-out forwards;
            opacity: 0;
        }

        .animate-slide-in-right {
            animation: slideInRight 0.8s ease-out forwards;
            opacity: 0;
        }

        .animate-bounce-in {
            animation: bounceIn 0.8s ease-out forwards;
            opacity: 0;
        }

        .pulse-animation {
            animation: pulse 2s infinite;
        }

        /* Responsive Design */
        @media (max-width: 768px) {
            .hero-title {
                font-size: 2.5rem;
            }
            
            .floating-cards {
                height: 300px;
            }
            
            .floating-card {
                min-width: 120px;
                padding: 1rem;
            }
            
            .section-title {
                font-size: 2rem;
            }
        }

        /* Intersection Observer Setup */
        .fade-in-section {
            opacity: 0;
            transform: translateY(20vh);
            visibility: hidden;
            transition: opacity 0.6s ease-out, transform 1.2s ease-out;
            will-change: opacity, visibility;
        }

        .fade-in-section.is-visible {
            opacity: 1;
            transform: none;
            visibility: visible;
        }
    </style>

    <script type="text/javascript">
        document.addEventListener('DOMContentLoaded', function() {
            // Intersection Observer for scroll animations
            const faders = document.querySelectorAll('.animate-fade-in-up');
            const appearOptions = {
                threshold: 0.1,
                rootMargin: "0px 0px -100px 0px"
            };

            const appearOnScroll = new IntersectionObserver(function(entries, appearOnScroll) {
                entries.forEach(entry => {
                    if (!entry.isIntersecting) {
                        return;
                    } else {
                        entry.target.style.opacity = '1';
                        entry.target.style.transform = 'translateY(0)';
                        appearOnScroll.unobserve(entry.target);
                    }
                });
            }, appearOptions);

            faders.forEach(fader => {
                appearOnScroll.observe(fader);
            });

            // Animated counter for statistics
            function animateCounters() {
                const counters = document.querySelectorAll('.stat-number');
                counters.forEach(counter => {
                    const target = parseInt(counter.getAttribute('data-target'));
                    const increment = target / 100;
                    
                    let current = 0;
                    const timer = setInterval(() => {
                        current += increment;
                        if (current >= target) {
                            current = target;
                            clearInterval(timer);
                        }
                        counter.textContent = Math.floor(current);
                    }, 20);
                });
            }

            // Trigger counter animation when stats section is visible
            const statsSection = document.querySelector('.stats-section');
            const statsObserver = new IntersectionObserver(function(entries) {
                entries.forEach(entry => {
                    if (entry.isIntersecting) {
                        animateCounters();
                        statsObserver.unobserve(entry.target);
                    }
                });
            }, { threshold: 0.5 });

            if (statsSection) {
                statsObserver.observe(statsSection);
            }

            // Parallax effect for hero section
            window.addEventListener('scroll', function() {
                const scrolled = window.pageYOffset;
                const heroSection = document.querySelector('.hero-section');
                if (heroSection) {
                    heroSection.style.transform = `translateY(${scrolled * 0.5}px)`;
                }
            });

            // Add stagger delay to feature cards
            const featureCards = document.querySelectorAll('.feature-card');
            featureCards.forEach((card, index) => {
                card.style.animationDelay = `${index * 0.1}s`;
            });
        });
    </script>
</asp:Content>