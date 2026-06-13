
document.getElementById("registerForm").addEventListener("submit", function (event) {
    var passwordField = document.getElementById("passwordInput");
    var errorDiv = document.getElementById("passwordError");
    if (passwordField.value.length < 6) {
        event.preventDefault();
        errorDiv.style.display = "block";
        passwordField.style.borderColor = "#e74c3c";
    }
    else {
        errorDiv.style.display = "none";
    }
});

document.getElementById("usernameInput").addEventListener("input", function () {

    var usernameErrorSpan = document.querySelector("[data-valmsg-for='Username']");

    if (usernameErrorSpan) {
        usernameErrorSpan.textContent = "";
    }
});
