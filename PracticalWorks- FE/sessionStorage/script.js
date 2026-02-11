// function ValidateEmail(email) {
//     //document.querySelector()- DOM method that finds the element based on the id from html page and stores it inside a variable
//     const emailInput = document.querySelector("#email");
//     const errorInput = document.querySelector("#error");

//     const email = emailInput.value;
//     const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
//     if(!emailPattern.test(email)){
//         errorInput.textContent = "invalid email address";
//     }
//     else{
//         errorInput.textContent = "";
//     }
// }

window.onload = function(){
    const savedName = sessionStorage.getItem("username");

    if(savedName){
        document.querySelector("#displayUsername").textContent = "Welcome back, " + savedName + "!";
    }
};

function saveUsername(){
    const name = document.querySelector("#username").value;
    sessionStorage.setItem("username",name);
    document.querySelector("#displayUsername").textContent = "welcome , "+ name;
}

function clearUsername(){
    sessionStorage.clear();
    document.querySelector("#displayUsername").textContent ="";
}