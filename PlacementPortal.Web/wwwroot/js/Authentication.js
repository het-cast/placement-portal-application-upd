console.log(`Hello Hello Authentication is working`);

$(document).on('click', "#PasswordToggle", function(){
    $(this).toggleClass("fa-eye-slash fa-eye");
    let passwordInputElement = document.getElementById("LoginPasswordInput");
    if(passwordInputElement.type == "password"){
      passwordInputElement.type = "text"
    }
    else if(passwordInputElement.type == "text"){
      passwordInputElement.type = "password"
    }
  })



$(document).on('click', "#LoginSubmit" , function(e){
    e.preventDefault();
    // let rememberMe = CheckRememberMe();
    
    let loginForm = $("#loginSubmitForm");
    $.validator.unobtrusive.parse(loginForm);
    let formData = new FormData(loginForm[0]);

    for (let [key, value] of formData.entries()) {
        console.log(`${key}: ${value}`);
    }

    console.log('asdkljf')
    // formData.append("RememberMe", rememberMe);

    // if(loginForm.valid()){
    //   AuthenticateUser(formData);
    // }
})