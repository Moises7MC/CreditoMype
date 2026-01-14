"use strict";

var KTSigninGeneral = (function () {
    var form;
    var submitButton;
    var validator;

    function isValidUrl(url) {
        try {
            new URL(url);
            return true;
        } catch (e) {
            return false;
        }
    }

    return {
        init: function () {
            form = document.querySelector("#kt_sign_in_form");
            submitButton = document.querySelector("#kt_sign_in_submit");

            validator = FormValidation.formValidation(form, {
                fields: {
                    usuario: {
                        validators: {                          
                            notEmpty: {
                                message: "Usuario es Requerido"
                            }
                        }
                    },
                    password: {
                        validators: {
                            notEmpty: {
                                message: "El password es obligatorio"
                            }
                        }
                    }
                },
                plugins: {
                    trigger: new FormValidation.plugins.Trigger(),
                    bootstrap: new FormValidation.plugins.Bootstrap5({
                        rowSelector: ".fv-row",
                        eleInvalidClass: "",
                        eleValidClass: ""
                    })
                }
            });

            var actionUrl = submitButton.closest("form").getAttribute("action");

            // 👉 Si el action es una URL válida (redirección directa)
            if (isValidUrl(actionUrl)) {
                submitButton.addEventListener("click", function (e) {
                    e.preventDefault();

                    validator.validate().then(function (status) {
                        if (status === "Valid") {
                            submitButton.setAttribute("data-kt-indicator", "on");
                            submitButton.disabled = true;

                            //Llamada a api de autenticación

                            setTimeout(function () {
                                submitButton.removeAttribute("data-kt-indicator");
                                submitButton.disabled = false;

                                var redirectUrl = form.getAttribute("data-kt-redirect-url");
                                if (redirectUrl) {
                                    location.href = redirectUrl;
                                }
                               
                            }, 2000);
                        } else {
                            Swal.fire({
                                text: "Lo siento, ocurrio algun error, vuelva a intentarlo.",
                                icon: "error",
                                buttonsStyling: false,
                                confirmButtonText: "Ok",
                                customClass: {
                                    confirmButton: "btn btn-primary"
                                }
                            });
                        }
                    });
                });
            }
            // 👉 Caso POST con Axios (login real)
            else {
                submitButton.addEventListener("click", function (e) {
                    e.preventDefault();

                    validator.validate().then(function (status) {
                        if (status === "Valid") {
                            submitButton.setAttribute("data-kt-indicator", "on");
                            submitButton.disabled = true;

                            axios
                                .post(actionUrl, new FormData(form))
                                .then(function (response) {
                                    if (response) {
                                        form.reset();
                                                                                
                                        const redirectUrl = form.getAttribute("data-kt-redirect-url");
                                        if (redirectUrl) {
                                            location.href = redirectUrl;
                                        }
                                    } else {
                                        Swal.fire({
                                            text: "Existe un error con el password.",
                                            icon: "error",
                                            buttonsStyling: false,
                                            confirmButtonText: "Ok, got it!",
                                            customClass: {
                                                confirmButton: "btn btn-primary"
                                            }
                                        });
                                    }
                                })
                                .catch(function () {
                                    Swal.fire({
                                        text: "Lo siento, ocurrio algun error, vuelva a intentarlo.",
                                        icon: "error",
                                        buttonsStyling: false,
                                        confirmButtonText: "Ok",
                                        customClass: {
                                            confirmButton: "btn btn-primary"
                                        }
                                    });
                                })
                                .finally(function () {
                                    submitButton.removeAttribute("data-kt-indicator");
                                    submitButton.disabled = false;
                                });
                        } else {
                            Swal.fire({
                                text: "Lo siento, ocurrio algun error, vuelva a intentarlo.",
                                icon: "error",
                                buttonsStyling: false,
                                confirmButtonText: "Ok",
                                customClass: {
                                    confirmButton: "btn btn-primary"
                                }
                            });
                        }
                    });
                });
            }
        }
    };
})();

KTUtil.onDOMContentLoaded(function () {
    KTSigninGeneral.init();
});
