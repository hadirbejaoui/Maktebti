let toastTimer;
function notify(text) {
    const toast = document.getElementById("toast");
    toast.textContent = text;
    toast.classList.add("show");
    clearTimeout(toastTimer);
    toastTimer = setTimeout(() => toast.classList.remove("show"), 2500);
}
async function add(bookId) {
    if (!document.getElementById("username")) {
        window.location.href = "/Identity/Account/Login";
        return;
    }
    try {
        const response = await fetch(`/Cart/AddItem?bookId=${bookId}`);
        if (response.ok) {
            document.getElementById("cartCount").textContent = await response.json();
            notify("Added to your cart");
        } else {
            notify("Not enough stock for this book");
        }
    } catch (err) {
        notify("Something went wrong");
    }
}
