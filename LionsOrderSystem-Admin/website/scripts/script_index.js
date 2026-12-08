let body = document.querySelector('body')

function pageLoaded() {
    checkIfUserIsLoggedIn();
    showUsername();
}

function getFetchPrefix()
{
    var prefix = "";

    if (window.location.hostname == "127.0.0.1")
    {
        prefix = "https://localhost:44373";
    }
    if (window.location.hostname == "lcvinderup.dk" || window.location.hostname == "admin.lcvinderup.dk")
    {
        prefix = "https://lcvinderup.dk";
    }

    return prefix;
}

function openLogin()
{
    sessionStorage.removeItem("login");

    const modalLogin = document.getElementById("modal-login");
    const user = document.getElementById("user");
    user.value = "";
    const pass = document.getElementById("pass");
    pass.value = "";

    modalLogin.classList.add("active");
    showUsername();
}

function closeLogin()
{
    const modalLogin = document.getElementById("modal-login");
    modalLogin.classList.remove("active");
    showUsername();
}

async function userLogin()
{
    sessionStorage.removeItem("login");
    showUsername();

    var name = "";

    const user = document.getElementById("user");
    const pass = document.getElementById("pass");

    const bruger = {
        initialer: user.value,
        navn: "",
        mail: "",
        adgangskode: pass.value,
        ordrebesked: false
    };

    await fetch(getFetchPrefix() + '/api/Users/ValidateUser', {
        method: "POST",
        body: JSON.stringify(bruger),
        headers: {
            'Content-Type': 'application/json'
        }
    })
    .then(res => { return res.json(); })
    .then(data => data.forEach(data => {
        name = data.navn
    }))
    .catch(error => console.log(error));

    if (name.length == 0)
    {
        alert("Initialer eller adgangskode er forkert");
        showUsername();
        return;
    }

    const login = JSON.parse(sessionStorage.getItem("login")) || [];
    login.push({
        initialer: user.value,
        navn: name
    });
    sessionStorage.setItem("login", JSON.stringify(login));

    const modalLogin = document.getElementById("modal-login");
    modalLogin.classList.remove("active");
    showUsername();
}

function checkIfUserIsLoggedIn()
{
    const login = JSON.parse(sessionStorage.getItem("login")) || [];
    if (login.length > 0 && login[0].navn.length > 0)
    {
        return;
    }
 
    const modalLogin = document.getElementById("modal-login");
    modalLogin.classList.add("active");
}

function showUsername()
{
    const loginButton = document.getElementById("user-login");
    const loginUser = JSON.parse(sessionStorage.getItem("login")) || [];
    if (loginUser.length > 0 && loginUser[0].navn.length > 0)
    {
        loginButton.textContent = loginUser[0].initialer;
        console.log("Logged in as: " + loginUser[0].initialer);
    } else {
        loginButton.textContent = "Login";
        console.log("Logged out");
    }
}
