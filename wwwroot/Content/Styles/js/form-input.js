const form = document.getElementById('form');
const firstname = document.getElementById('FirstName');
const lastname = document.getElementById('LastName');
const email = document.getElementById('Email');
const password = document.getElementById('Password');
const password2 = document.getElementById('password2');
const agencyname = document.getElementById('agencyname');
const consotioAffi = document.getElementById('consotioAffi');
const jobType = document.getElementById('jobType');
const address = document.getElementById('address');
const city = document.getElementById('city');
const myState = document.getElementById('State');
const postalcode = document.getElementById('postalcode');
const Country = document.getElementById('Country');
const phonenumber = document.getElementById('phonenumber');
const formLogin = document.getElementById('formLogin');
const emailLogin = document.getElementById('emailLogin');
const passwordLogin = document.getElementById('passwordLogin');

//Show input error messages
function showError(input, message) {
    const formGroup = input.parentElement;
    formGroup.className = 'form-group error';
    const small = formGroup.querySelector('small');
    small.innerText = message;
}

//show success colour
function showSucces(input) {
    const formGroup = input.parentElement;
    formGroup.className = 'form-group success';
}

//check email is valid
function checkEmail(input) {
    const re = /^(([^<>()\[\]\\.,;:\s@"]+(\.[^<>()\[\]\\.,;:\s@"]+)*)|(".+"))@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\])|(([a-zA-Z\-0-9]+\.)+[a-zA-Z]{2,}))$/;
    if (re.test(input.value.trim())) {
        showSucces(input)
    } else {
        showError(input, 'Email is not invalid');
    }
}


//checkRequired fields
function checkRequired(inputArr) {
    inputArr.forEach(function (input) {
        if (input.value.trim() === '') {
            showError(input, `${getFieldName(input)} is required`)
        } else {
            showSucces(input);
        }
    });
}


//check input Length
function checkLength(input, min, max) {
    if (input.value.length < min) {
        showError(input, `${getFieldName(input)} must be at least ${min} characters`);
    } else if (input.value.length > max) {
        showError(input, `${getFieldName(input)} must be les than ${max} characters`);
    } else {
        showSucces(input);
    }
}

//get FieldName
function getFieldName(input) {
    return input.id.charAt(0).toUpperCase() + input.id.slice(1);
}
// check passwords match
function checkPasswordMatch(input1, input2) {
    if (input1.value !== input2.value) {
        showError(input2, 'Passwords do not match');
    }
}
//Event Listeners
//form.addEventListener('submit', function (e) {
//    e.preventDefault();
   
//    checkLength(firstname, 3, 15);
//    checkLength(lastname, 3, 15);
//     checkLength(password, 6, 25);
//    checkEmail(email);
//});

// formLogin.addEventListener('submit', function (e) {
//     e.preventDefault();
//     checkRequired([emailLogin]);
//     checkEmail(email);
// });
function myPassword() {

    var x = document.getElementById("Password");
    console.log("mypassword call");
    if (x.type === "password") {
        x.type = "text";
    } else {
        x.type = "password";
    }
}

function myPassword2() {
    var x = document.getElementById("password2");
    if (x.type === "password") {
        x.type = "text";
    } else {
        x.type = "password";
    }
}

// function passwordLogin() {
//     var x = document.getElementById("passwordLogin");
//     if (x.type === "password") {
//         x.type = "text";
//     } else {
//         x.type = "password";
//     }
// }




