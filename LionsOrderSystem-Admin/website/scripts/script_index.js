let body = document.querySelector('body')

function pageLoaded() {
    checkIfUserIsLoggedIn();
    showUsername();
    displayDashbord();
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
    displayDashbord();
}

function closeLogin()
{
    const modalLogin = document.getElementById("modal-login");
    modalLogin.classList.remove("active");
    showUsername();
    displayDashbord();
}

async function userLogin()
{
    sessionStorage.removeItem("login");
    showUsername();
    displayDashbord();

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
    displayDashbord();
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
    } else {
        loginButton.textContent = "Login";
    }
}

function displayDashbord()
{
    const dashboard = document.getElementsByClassName("dashboard")[0];

    const login = JSON.parse(sessionStorage.getItem("login")) || [];
    if (login.length == 0 || login[0].navn.length == 0)
    {
        dashboard.style.display = "none";
        return;
    }

    dashboard.style.display = "flex";

    updateProducts();
    updateAddresses();
    updateOrders();
}

async function updateProducts()
{
    var countSale = 0;
    var countActive = 0;
    var countTotal = 0;

    await fetch(getFetchPrefix() + '/api/Products/GetAllProducts/Alle')
    .then(res => { return res.json(); })
    .then(data => data.forEach(data => {
        if (data.aktiv && !data.udsolgt && !data.ikkefrigivet) countSale += 1;
        if (data.aktiv) countActive += 1;
        countTotal += 1;
    }));

    const prodSale = document.getElementById("prod-sale");
    prodSale.textContent = "Til salg: " + countSale;

    const prodActive = document.getElementById("prod-active");
    prodActive.textContent = "Aktive: " + countActive;

    const prodTotal = document.getElementById("prod-total");
    prodTotal.textContent = "I alt: " + countTotal;
}

async function updateAddresses()
{
    var countRoutes = 0;
    var countActive = 0;
    var countTotal = 0;

    await fetch(getFetchPrefix() + '/api/Addresses/GetAllAddresses?onlyActive=false')
    .then(res => { return res.json(); })
    .then(data => data.forEach(data => {
        if (data.x_rute != null && data.x_rute.length > 0) countRoutes += 1;
        if (data.x_aktiv) countActive += 1;
        countTotal += 1;
    }));

    const addrRoutes = document.getElementById("addr-routes");
    addrRoutes.textContent = "Med rute: " + countRoutes;

    const addrActive = document.getElementById("addr-active");
    addrActive.textContent = "Aktive: " + countActive;

    const addrTotal = document.getElementById("addr-total");
    addrTotal.textContent = "I alt: " + countTotal;
}

async function updateOrders()
{
    var countPrice = 0;
    var countTotal = 0;
    var countBetalt = 0;

    await fetch(getFetchPrefix() + '/api/Orders/GetAllOrders?onlyNotPayed=false')
    .then(res => { return res.json(); })
    .then(data => data.forEach(data => {
        countPrice += data.totalpris
        countTotal += 1;
        if (data.betalingsdato > "2000-01-01") countBetalt += 1;
    }));

    const ordPrice = document.getElementById("ord-price");
    ordPrice.textContent = "Beløb: " + countPrice + " kr.";

    const ordTotal = document.getElementById("ord-total");
    ordTotal.textContent = "Bestilt: " + countTotal;

    const ordPaid = document.getElementById("ord-paid");
    ordPaid.textContent = "Betalt: " + countBetalt;
}
