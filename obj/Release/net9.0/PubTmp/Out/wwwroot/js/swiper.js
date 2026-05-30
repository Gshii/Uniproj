const swiper = new Swiper('.swiper', {
    navigation: {
        nextEl: '.swiper-button-next',
        prevEl: '.swiper-button-prev',
    },
    keyboard: {
        enabled: true,
        onlyInViewport: true
    },
    pagination: {
        el: ".swiper-pagination",
        type: "fraction",
    }
});
