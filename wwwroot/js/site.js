// HTML icindeki menu dugmesini ve gezinme bolumunu bul.
const menuButton = document.querySelector('.menu-toggle');
const navigation = document.getElementById('navigation');

if (menuButton && navigation) {
    menuButton.addEventListener('click', function () {
        // Menu kapaliysa ac; aciksa kapat.
        const isCurrentlyOpen = menuButton.getAttribute('aria-expanded') === 'true';
        const shouldOpen = !isCurrentlyOpen;

        // Erisilebilirlik bilgisi ve CSS sinifi ayni durumu yansitir.
        menuButton.setAttribute('aria-expanded', String(shouldOpen));
        navigation.classList.toggle('open', shouldOpen);
    });
}
