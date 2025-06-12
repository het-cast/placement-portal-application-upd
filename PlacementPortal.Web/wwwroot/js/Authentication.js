console.log(`Hello Hello Authentication is working`);

$(document).on("click", "#PasswordToggle", function () {
  $(this).toggleClass("fa-eye-slash fa-eye");
  let passwordInputElement = document.getElementById("LoginPasswordInput");
  if (passwordInputElement.type == "password") {
    passwordInputElement.type = "text";
  } else if (passwordInputElement.type == "text") {
    passwordInputElement.type = "password";
  }
});

$(document).on("click", "#LoginSubmit", function (e) {
  e.preventDefault();
  let rememberMe = CheckRememberMe();


  let loginForm = $("#loginSubmitForm");
  $.validator.unobtrusive.parse(loginForm);
  let formData = new FormData(loginForm[0]);

  formData.append("rememberMe", rememberMe);

  for (let [key, value] of formData.entries()) {
    console.log(`${key}: ${value}`);
  }

  console.log("asdkljf");
  // formData.append("RememberMe", rememberMe);

  if (loginForm.valid()) {
    AuthenticateUser(formData);
  }
});

function CheckRememberMe(){
  let rememberMe = $("#RememberMe").prop("checked");
  return rememberMe;
}


function AuthenticateUser(formData) {
  $.ajax({
    url: "/Authentication/AuthenticateUser",
    type: "POST",
    data: formData,
    processData: false,
    contentType: false,
    success: function (response) {
      if (response.success) {
        console.log(response.token);
        window.location.href = response.redirectToUrl;
      } else {
        // toastr.error(response.message);
        console.error(response.message);
      }
    },
    error: function (xhr, status, error) {
      alert("An error occurred: " + error);
    },
  });
}
