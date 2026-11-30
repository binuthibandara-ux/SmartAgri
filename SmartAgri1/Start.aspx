
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Start.aspx.cs" Inherits="SmartAgri1.Start" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />

    <title>Welcome to SmartAgri</title>

    <link rel="icon"
      type="image/png"
      href="Images/agrilogo.png" />

    <style>
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }

        body {
            font-family: 'Segoe UI', Arial, sans-serif;
            min-height: 100vh;
            overflow: hidden;
            background: #061f15;
        }

        /* Main welcome screen */
        .welcome-screen {
            min-height: 100vh;
            width: 100%;
            display: flex;
            align-items: center;
            justify-content: center;
            text-align: center;
            position: relative;
            overflow: hidden;

            background:
                radial-gradient(
                    circle at 20% 20%,
                    rgba(38, 120, 70, 0.25),
                    transparent 35%
                ),
                radial-gradient(
                    circle at 80% 80%,
                    rgba(25, 110, 65, 0.25),
                    transparent 35%
                ),
                linear-gradient(
                    135deg,
                    #031b11,
                    #073d25,
                    #02190f
                );
        }

        /* Decorative glowing circles */
        .glow {
            position: absolute;
            border-radius: 50%;
            filter: blur(2px);
            pointer-events: none;
            animation: floatGlow 7s ease-in-out infinite alternate;
        }

        .glow-one {
            width: 350px;
            height: 350px;
            background: rgba(54, 168, 82, 0.10);
            top: -120px;
            left: -100px;
        }

        .glow-two {
            width: 450px;
            height: 450px;
            background: rgba(91, 190, 110, 0.08);
            bottom: -180px;
            right: -120px;
            animation-delay: 2s;
        }

        .glow-three {
            width: 180px;
            height: 180px;
            background: rgba(54, 168, 82, 0.10);
            top: 55%;
            left: 10%;
            animation-delay: 1s;
        }

        @keyframes floatGlow {
            from {
                transform: translateY(0) scale(1);
            }

            to {
                transform: translateY(-35px) scale(1.12);
            }
        }

        /* Subtle decorative line */
        .background-line {
            position: absolute;
            width: 600px;
            height: 600px;
            border: 1px solid rgba(255,255,255,0.035);
            border-radius: 50%;
            pointer-events: none;
        }

        .line-one {
            top: -300px;
            right: -150px;
        }

        .line-two {
            bottom: -400px;
            left: -200px;
            width: 750px;
            height: 750px;
        }

        /* Main content */
        .welcome-content {
            position: relative;
            z-index: 2;
            padding: 30px;
            max-width: 850px;
            width: 100%;
        }

        /* Small top label */
        .top-label {
            color: #8ed9a0;
            font-size: 13px;
            letter-spacing: 5px;
            text-transform: uppercase;
            margin-bottom: 25px;
            opacity: 0;
            animation: fadeIn 1s ease forwards;
            animation-delay: 0.2s;
        }

        /* Animated project name */
        .logo-text {
            color: #ffffff;
            font-size: clamp(48px, 9vw, 90px);
            font-weight: 750;
            letter-spacing: 4px;
            min-height: 110px;
            text-shadow: 0 0 30px rgba(106, 230, 137, 0.25);
        }

        .logo-text span {
            display: inline-block;
            opacity: 0;
            animation: letterAppear 0.5s ease forwards;
        }

        @keyframes letterAppear {
            from {
                opacity: 0;
                transform: translateY(30px);
            }

            to {
                opacity: 1;
                transform: translateY(0);
            }
        }

        /* Green accent line */
        .accent-line {
            width: 75px;
            height: 4px;
            background: #4bd66d;
            border-radius: 10px;
            margin: 15px auto 25px;
            transform: scaleX(0);
            animation: lineAppear 0.7s ease forwards;
            animation-delay: 1.8s;
        }

        @keyframes lineAppear {
            to {
                transform: scaleX(1);
            }
        }

        /* Tagline */
        .tagline {
            color: #e0f2e5;
            font-size: clamp(17px, 3vw, 23px);
            font-weight: 500;
            letter-spacing: 2px;
            opacity: 0;
            animation: fadeIn 1s ease forwards;
            animation-delay: 2.2s;
        }

        .description {
            color: #b7d2bf;
            font-size: 15px;
            line-height: 1.8;
            max-width: 550px;
            margin: 20px auto 0;
            opacity: 0;
            animation: fadeIn 1s ease forwards;
            animation-delay: 2.6s;
        }

        /* Get started button */
        .start-button {
            display: inline-block;
            margin-top: 40px;
            padding: 16px 45px;

            background: linear-gradient(
                135deg,
                #39bd5d,
                #208b43
            );

            color: white;
            text-decoration: none;
            font-size: 15px;
            font-weight: 700;
            letter-spacing: 1.5px;

            border-radius: 40px;
            border: 1px solid rgba(255,255,255,0.15);

            box-shadow: 0 8px 30px rgba(42, 180, 80, 0.25);

            opacity: 0;
            animation: fadeIn 1s ease forwards;
            animation-delay: 3s;

            transition: all 0.3s ease;
        }

        .start-button:hover {
            transform: translateY(-5px);
            background: linear-gradient(
                135deg,
                #50d976,
                #2ba653
            );

            box-shadow: 0 12px 35px rgba(42, 220, 90, 0.35);
            color: white;
        }

        .arrow {
            display: inline-block;
            margin-left: 8px;
            transition: transform 0.3s ease;
        }

        .start-button:hover .arrow {
            transform: translateX(5px);
        }

        /* Footer */
        .footer-text {
            position: absolute;
            bottom: 25px;
            width: 100%;
            text-align: center;
            color: rgba(255,255,255,0.45);
            font-size: 12px;
            letter-spacing: 1px;
            z-index: 2;
        }

        @keyframes fadeIn {
            from {
                opacity: 0;
                transform: translateY(18px);
            }

            to {
                opacity: 1;
                transform: translateY(0);
            }
        }

        /* Responsive design */
        @media (max-width: 600px) {
            .logo-text {
                letter-spacing: 2px;
                min-height: 75px;
            }

            .top-label {
                font-size: 10px;
                letter-spacing: 3px;
            }

            .description {
                font-size: 13px;
            }

            .start-button {
                padding: 14px 35px;
            }
        }

        /* Accessibility */
        @media (prefers-reduced-motion: reduce) {
            *, *::before, *::after {
                animation-duration: 0.01ms !important;
                animation-delay: 0ms !important;
                transition-duration: 0.01ms !important;
            }

            .logo-text span {
                opacity: 1;
            }
        }
    </style>
</head>

<body>

    <form id="form1" runat="server">

        <div class="welcome-screen">

            <!-- Background decorations -->
            <div class="glow glow-one"></div>
            <div class="glow glow-two"></div>
            <div class="glow glow-three"></div>

            <div class="background-line line-one"></div>
            <div class="background-line line-two"></div>

            <!-- Main content -->
            <div class="welcome-content">

                <p class="top-label">
                    Intelligent Agriculture Solutions
                </p>

                <h1 class="logo-text" id="logoText"></h1>

                <div class="accent-line"></div>

                <p class="tagline">
                    Smart Farming. Smarter Future.
                </p>

                <p class="description">
                    Empowering farmers with intelligent agricultural
                    technology, innovative solutions and a sustainable
                    future for agriculture.
                </p>

                <a href="Home.aspx" class="start-button">
                    GET STARTED
                    <span class="arrow">→</span>
                </a>

            </div>

            <!-- Footer -->
            <div class="footer-text">
                © 2026 SmartAgri | Growing a Smarter Future
            </div>

        </div>

    </form>

    <!-- Letter-by-letter animation -->
    <script>
        const projectName = "SmartAgri";
        const logo = document.getElementById("logoText");

        projectName.split("").forEach((letter, index) => {

            const span = document.createElement("span");

            span.textContent = letter;
            span.style.animationDelay = (index * 0.18) + "s";

            logo.appendChild(span);

        });
    </script>

</body>
</html>
