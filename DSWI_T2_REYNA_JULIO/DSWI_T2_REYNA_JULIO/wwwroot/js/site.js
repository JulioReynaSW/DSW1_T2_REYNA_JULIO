// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

document.addEventListener("DOMContentLoaded", function () {
    const mensajes = document.querySelectorAll(".alert-dismissible");

    mensajes.forEach(function (mensaje) {
        setTimeout(function () {
            mensaje.style.transition = "opacity 0.5s ease";
            mensaje.style.opacity = "0";

            setTimeout(function () {
                mensaje.remove();
            }, 500);
        }, 3000);
    });
});
