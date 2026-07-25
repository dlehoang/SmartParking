// ===============================
// Typing Effect
// ===============================

const words = [
    "Quản lý bãi đỗ xe thông minh",
    "Đặt chỗ trực tuyến dễ dàng",
    "Thanh toán nhanh chóng",
    "Theo dõi vị trí theo thời gian thực"
];

let wordIndex = 0;
let charIndex = 0;
let isDeleting = false;

const typing = document.getElementById("typing");

function typeEffect() {

    if (!typing) return;

    const current = words[wordIndex];

    if (!isDeleting) {

        typing.innerHTML = current.substring(0, charIndex++);

        if (charIndex > current.length) {

            isDeleting = true;

            setTimeout(typeEffect, 1500);

            return;
        }

    }
    else {

        typing.innerHTML = current.substring(0, charIndex--);

        if (charIndex < 0) {

            isDeleting = false;

            wordIndex++;

            if (wordIndex >= words.length)
                wordIndex = 0;
        }
    }

    setTimeout(typeEffect, isDeleting ? 50 : 100);
}

typeEffect();


// ===============================
// Fade Animation
// ===============================

const observer = new IntersectionObserver(entries => {

    entries.forEach(entry => {

        if (entry.isIntersecting) {

            entry.target.classList.add("show");

        }

    });

}, {

    threshold: 0.2

});

document.querySelectorAll(".feature-card").forEach(card => {

    card.classList.add("fadeUp");

    observer.observe(card);

});

document.querySelectorAll(".card").forEach(card => {

    observer.observe(card);

});


// ===============================
// Navbar Scroll
// ===============================

window.addEventListener("scroll", function () {

    const nav = document.querySelector(".navbar");

    if (window.scrollY > 80) {

        nav.classList.add("shadow-lg");

        nav.style.background = "#0d6efd";

    }
    else {

        nav.classList.remove("shadow-lg");

        nav.style.background = "";

    }

});


// ===============================
// Hero Parallax
// ===============================

window.addEventListener("scroll", function () {

    const hero = document.querySelector(".hero");

    if (!hero) return;

    hero.style.backgroundPositionY = window.pageYOffset * 0.45 + "px";

});


// ===============================
// Auto Carousel
// ===============================

const carousel = document.querySelector("#parkingCarousel");

if (carousel) {

    new bootstrap.Carousel(carousel, {

        interval: 3000,

        pause: false,

        ride: "carousel"

    });

}


// ===============================
// Counter Animation
// ===============================

const counters = document.querySelectorAll(".counter");

counters.forEach(counter => {

    counter.innerText = "0";

    const update = () => {

        const target = +counter.getAttribute("data-target");

        const c = +counter.innerText;

        const increment = target / 100;

        if (c < target) {

            counter.innerText = `${Math.ceil(c + increment)}`;

            setTimeout(update, 20);

        }

        else {

            counter.innerText = target;

        }

    };

    update();

});