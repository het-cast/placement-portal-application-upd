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

  if (loginForm.valid()) {
    AuthenticateUser(formData);
  }
});

$(document).on('click', "#addStudentSubmit", function(e){
  e.preventDefault();

  let addStudentForm = $("#addStudentForm");
  $.validator.unobtrusive.parse(addStudentForm);
  let addStudentFormData = new FormData(addStudentForm[0]);

  for (let [key, value] of addStudentFormData.entries()) {
    console.log(`${key}: ${value}`);
  }

  if (addStudentForm.valid()) {
    AddStudentCredentials(addStudentFormData);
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
        toastr.success(response.message)
      } else {
        toastr.error(response.message);
        console.error(response.message);
      }
    },
    error: function (xhr, status, error) {
      alert("An error occurred: " + error);
    },
  });
}

function AddStudentCredentials(formData) {
  $.ajax({
    url: "/Authentication/AddStudentCredentials",
    type: "POST",
    data: formData,
    processData: false,
    contentType: false,
    success: function (response) {
      if (response.success) {
        console.log(response.token);
        toastr.success(response.message)
      } else {
        toastr.error(response.message);
        console.error(response.message);
      }
    },
    error: function (xhr, status, error) {
      alert("An error occurred: " + error);
    },
  });
}

