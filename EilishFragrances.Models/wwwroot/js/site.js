document.addEventListener("DOMContentLoaded", function() {
    updateCartCounter();
});

function updateCartCounter() {
    fetch('/Cart/GetCartCount')
        .then(response => response.json())
        .then(count => {
            const cartLinks = document.querySelectorAll('.nav-cart');

            cartLinks.forEach(link => {
                link.innerText = `CART (${count})`;
            });
        })
        .catch(err => console.error("Cart count error:", err));
}