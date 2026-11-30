<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Home.aspx.cs"
    Inherits="SmartAgri.Home" %>

    <%@ Register Src="~/Controls/LanguageSwitcher.ascx"
    TagPrefix="uc"
    TagName="LanguageSwitcher" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">

    <meta charset="utf-8" />

    <meta name="viewport"
        content="width=device-width, initial-scale=1" />

    <title>SmartAgri - Smart Agriculture</title>
    <link rel="icon"
      type="image/png"
      href="Images/agrilogo.png" />


    <!-- Bootstrap CSS -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css"
        rel="stylesheet" />


    <!-- Bootstrap Icons -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css"
        rel="stylesheet" />


    <!-- Our External CSS -->
    <link href="css/Home.css"
        rel="stylesheet"
        type="text/css" />

</head>


<body
    data-language="<%= Session["Language"] ?? "en" %>"
    data-translations-url="<%= ResolveUrl("~/Translations/AutoTranslations.json") %>">

<form id="form1" runat="server">


    <!-- ================================================= -->
    <!-- NAVIGATION BAR -->
    <!-- ================================================= -->

    <nav class="navbar navbar-expand-lg bg-white shadow-sm">

        <div class="container">


            <!-- Logo + SmartAgri Name -->

            <a href="Home.aspx"
               class="navbar-brand d-flex align-items-center">

                <img src="Images/agrilogo.png"
                     class="smartagri-logo"
                     alt="SmartAgri Logo" />

                <span class="brand-name">
                    SmartAgri
                </span>

            </a>


            <!-- Mobile Navigation Button -->

            <button class="navbar-toggler"
                    type="button"
                    data-bs-toggle="collapse"
                    data-bs-target="#navbarMenu">

                <span class="navbar-toggler-icon"></span>

            </button>


            <!-- Navigation Links -->

            <div class="collapse navbar-collapse"
                 id="navbarMenu">

                <ul class="navbar-nav ms-auto align-items-lg-center">

                <li class="nav-item ms-lg-3">
    <uc:LanguageSwitcher ID="LanguageSwitcher1"
        runat="server" />
</li>
                    <!-- Home -->

                    <li class="nav-item">

                        <a class="nav-link active"
                           href="Home.aspx">

                            Home

                        </a>

                    </li>


                    <!-- Features -->

                    <li class="nav-item">

                        <a class="nav-link"
                           href="#features">

                            Features

                        </a>

                    </li>


                    <!-- About -->

                    <li class="nav-item">

                        <a class="nav-link"
                           href="#about">

                            About

                        </a>

                    </li>


                    <!-- Login -->

                    <li class="nav-item ms-lg-3">

                        <a href="Login.aspx"
                           class="btn btn-outline-success login-btn">

                            Login

                        </a>

                    </li>


                    <!-- Register -->

                    <li class="nav-item ms-lg-2">

                        <a href="Register.aspx"
                           class="btn btn-success register-btn">

                            Register

                        </a>

                    </li>


                </ul>

            </div>

        </div>

    </nav>



    <!-- ================================================= -->
    <!-- HERO SECTION -->
    <!-- ================================================= -->

    <section class="hero-section">

        <div class="container">

            <div class="row align-items-center">


                <!-- Hero Left Side -->

                <div class="col-lg-6 hero-content">


                    <p class="hero-small-title">

                        SMART AGRICULTURE

                    </p>


                    <h1 class="hero-title">

                        Smarter Farming.
                        <br />

                        Better Future.

                    </h1>


                    <p class="hero-description">

                        SmartAgri uses artificial intelligence
                        and agricultural data to help farmers
                        make smarter decisions, improve
                        productivity and reduce resource wastage.

                    </p>


                    <!-- Buttons -->

                    <div class="hero-buttons">

                        <a href="Register.aspx"
                           class="btn btn-success btn-lg">

                            Get Started

                        </a>


                        <a href="#features"
                           class="btn btn-outline-success btn-lg">

                            Learn More

                        </a>

                    </div>


                </div>



                <!-- Hero Right Side -->

                <!--div class="col-lg-6 text-center">


                    <img src="images/smartagri.jpg"
                         class="hero-image"
                         alt="smart agriculture" />


                </--div-->
                <div class="col-lg-6 text-center">

    <video class="hero-video"
           autoplay
           muted
           loop
           playsinline
           >

        <source src="video/agrivideo.mp4" type="video/mp4" />

        Your browser does not support the video tag.

    </video>

</div>


            </div>

        </div>

    </section>



    <!-- ================================================= -->
    <!-- FEATURES SECTION -->
    <!-- ================================================= -->

    <section id="features"
             class="features-section">


        <div class="container">


            <!-- Section Heading -->

            <div class="section-heading text-center">


                <p class="section-small-title">

                    SMARTAGRI FEATURES

                </p>


                <h2>

                    Intelligent Agriculture Solutions

                </h2>


                <p class="section-description">

                    Technology that helps farmers make
                    better agricultural decisions.

                </p>


            </div>



            <!-- Feature Cards -->

            <div class="row g-4">


                <!-- Feature 1 -->

                <div class="col-md-6 col-lg-3">

                    <div class="feature-card text-center">


                        <div class="feature-icon">

                            <i class="bi bi-flower1"></i>

                        </div>


                        <h5>

                            AI Crop Recommendation

                        </h5>


                        <p>

                            Get suitable crop recommendations
                            based on soil and weather conditions.

                        </p>


                    </div>

                </div>



                <!-- Feature 2 -->

                <div class="col-md-6 col-lg-3">

                    <div class="feature-card text-center">


                        <div class="feature-icon">

                            <i class="bi bi-shield-check"></i>

                        </div>


                        <h5>

                            Disease Detection

                        </h5>


                        <p>

                            Detect plant diseases using
                            AI-powered image analysis.

                        </p>


                    </div>

                </div>



                <!-- Feature 3 -->

                <div class="col-md-6 col-lg-3">

                    <div class="feature-card text-center">


                        <div class="feature-icon">

                            <i class="bi bi-droplet"></i>

                        </div>


                        <h5>

                            Smart Irrigation

                        </h5>


                        <p>

                            Get intelligent irrigation
                            recommendations for your crops.

                        </p>


                    </div>

                </div>



                <!-- Feature 4 -->

                <div class="col-md-6 col-lg-3">

                    <div class="feature-card text-center">


                        <div class="feature-icon">

                            <i class="bi bi-graph-up"></i>

                        </div>


                        <h5>

                            Yield Prediction

                        </h5>


                        <p>

                            Predict expected crop yield
                            using agricultural data.

                        </p>


                    </div>

                </div>


            </div>

        </div>

    </section>



    <!-- ================================================= -->
    <!-- ABOUT SECTION -->
    <!-- ================================================= -->

    <section id="about"
             class="about-section">


        <div class="container">


            <div class="row align-items-center">


                <!-- About Text -->

                <div class="col-lg-6">


                    <p class="section-small-title">

                        ABOUT SMARTAGRI

                    </p>


                    <h2 class="about-title">

                        Technology for Better Agriculture

                    </h2>


                    <p class="about-text">

                        SmartAgri is an intelligent agricultural
                        decision-support system designed to help
                        farmers make informed decisions using
                        artificial intelligence and agricultural data.

                    </p>


                    <p class="about-text">

                        The system provides intelligent support
                        for crop selection, plant disease detection,
                        irrigation management and yield prediction.

                    </p>


                </div>



                <!-- About Image -->

                <div class="col-lg-6 text-center">


                    <img src="Images/agri.jpg"
                         class="about-image"
                         alt="Agriculture" />


                </div>


            </div>

        </div>

    </section>



    <!-- ================================================= -->
    <!-- FOOTER -->
    <!-- ================================================= -->

    <footer class="footer-section">


        <div class="container text-center">


            <p>

                © 2026 SmartAgri. All Rights Reserved.

            </p>


        </div>

    </footer>



</form>


<!-- Bootstrap JavaScript -->

<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js">
</script>

<script src="<%= ResolveUrl("~/Scripts/auto-translate.js") %>"></script>
</body>

</html>