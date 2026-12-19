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
        displayDashbord();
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
    const dashboard1 = document.getElementsByClassName("dashboard")[0];
    const dashboard2 = document.getElementsByClassName("dashboard")[1];
    const dashboard3 = document.getElementsByClassName("dashboard")[2];
    const dashboard4 = document.getElementsByClassName("dashboard")[3];

    const login = JSON.parse(sessionStorage.getItem("login")) || [];
    if (login.length == 0 || login[0].navn.length == 0)
    {
        dashboard1.style.display = "none";
        dashboard2.style.display = "none";
        dashboard3.style.display = "none";
        dashboard4.style.display = "none";
        return;
    }

    dashboard1.style.display = "flex";
    dashboard2.style.display = "flex";
    dashboard3.style.display = "flex";
    dashboard4.style.display = "flex";

    updateProducts();
    updateAddresses();
    updateOrders();
    updateText();
    updatePayment();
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

    const ordPaid = document.getElementById("ord-paid");
    ordPaid.textContent = "Betalt: " + countBetalt;

    const ordTotal = document.getElementById("ord-total");
    ordTotal.textContent = "I alt: " + countTotal;
}

async function updateText()
{
    var text1 = "";
    var text2 = "";

    await fetch(getFetchPrefix() + '/api/Text/GetText/1')
    .then(res => { return res.json(); })
    .then(data => {
        text1 = data.tekst;
    });

    await fetch(getFetchPrefix() + '/api/Text/GetText/2')
    .then(res => { return res.json(); })
    .then(data => {
        text2 = data.tekst;
    });

    const areaText1 = document.getElementById("area-text-delivery");
    areaText1.value = text1;
    const areaText2 = document.getElementById("area-text-pickup");
    areaText2.value = text2;
}

async function updatePayment()
{
    var bank = 0;
    var mobilepay = 0;
    var kreditkort = 0;
    var kontant = 0;

    await fetch(getFetchPrefix() + '/api/Payment/GetPayment/1')
    .then(res => { return res.json(); })
    .then(data => {
        bank = data.bank;
        mobilepay = data.mobilepay;
        kreditkort = data.kreditkort;
        kontant = data.kontant;
    });

    const payBank = document.getElementsByClassName("pay-input")[0];
    const payLabelBank = document.getElementById("pay-label-bank");
    payBank.checked = bank;
    payLabelBank.style.color = bank ? 'green' : 'white';
    payLabelBank.style.fontWeight = bank ? 'bold' : 'normal';
    const payMobilepay = document.getElementsByClassName("pay-input")[1];
    const payLabelMobilepay = document.getElementById("pay-label-mobilepay");
    payMobilepay.checked = mobilepay;
    payLabelMobilepay.style.color = mobilepay ? 'green' : 'white';
    payLabelMobilepay.style.fontWeight = mobilepay ? 'bold' : 'normal';
    const payCreditcard = document.getElementsByClassName("pay-input")[2];
    const payLabelCreditcard = document.getElementById("pay-label-kreditkort");
    payCreditcard.checked = kreditkort;
    payLabelCreditcard.style.color = kreditkort ? 'green' : 'gray';
    payLabelCreditcard.style.fontWeight = kreditkort ? 'bold' : 'normal';
    const payCash = document.getElementsByClassName("pay-input")[3];
    const payLabelCash = document.getElementById("pay-label-kontant");
    payCash.checked = kontant;
    payLabelCash.style.color = kontant ? 'green' : 'white';
    payLabelCash.style.fontWeight = kontant ? 'bold' : 'normal';
}

async function editText1()
{
    const textEdit = document.getElementById("text-edit-delivery");
    const areaText = document.getElementById("area-text-delivery");
    if (areaText.readOnly == true) {
        areaText.readOnly = false;
        textEdit.textContent = "Gem";

    } else {
        await saveText(1, areaText.value);
        areaText.readOnly = true;
        textEdit.textContent = "Rediger";
        updateText();
    }
}

async function editText2()
{
    const textEdit = document.getElementById("text-edit-pickup");
    const areaText = document.getElementById("area-text-pickup");
    if (areaText.readOnly == true) {
        areaText.readOnly = false;
        textEdit.textContent = "Gem";

    } else {
        await saveText(2, areaText.value);
        areaText.readOnly = true;
        textEdit.textContent = "Rediger";
        updateText();
    }
}

async function saveText(id, text)
{
    const newtext = {
        id: id,
        tekst: text
    };

    const response = await fetch(getFetchPrefix() + '/api/Text/SetText', {
        method: "POST",
        body: JSON.stringify(newtext),
        headers: {
            'Content-Type': 'application/json'
        }
    });

    if (!response.ok)
    {
        console.log("Error: " + response.statusText);
        return;
    }
}

async function editPayment()
{
    const payLabelBank = document.getElementById("pay-label-bank");
    payLabelBank.style.color = 'white';
    payLabelBank.style.fontWeight = 'normal';
    const payLabelMobilepay = document.getElementById("pay-label-mobilepay");
    payLabelMobilepay.style.color = 'white';
    payLabelMobilepay.style.fontWeight = 'normal';
    const payLabelCreditcard = document.getElementById("pay-label-kreditkort");
    payLabelCreditcard.style.color = 'gray';
    payLabelCreditcard.style.fontWeight = 'normal';
    const payLabelCash = document.getElementById("pay-label-kontant");
    payLabelCash.style.color = 'white';
    payLabelCash.style.fontWeight = 'normal';

    const payEdit = document.getElementById("pay-edit");
    const payBank = document.getElementsByClassName("pay-input")[0];
    const payMobilepay = document.getElementsByClassName("pay-input")[1];
    const payCreditcard = document.getElementsByClassName("pay-input")[2];
    const payCash = document.getElementsByClassName("pay-input")[3];
    if (payBank.disabled == true) {
        payBank.disabled = false;
        payMobilepay.disabled = false;
        //payCreditcard.disabled = false;
        payCash.disabled = false;
        payEdit.textContent = "Gem";

    } else {
        await savePayment(1, payBank.checked, payMobilepay.checked, payCreditcard.checked, payCash.checked);
        payBank.disabled = true;
        payMobilepay.disabled = true;
        //payCreditcard.disabled = true;
        payCash.disabled = true;
        payEdit.textContent = "Rediger";
        updatePayment();
    }
}

async function savePayment(id, bank, mobilepay, creditcard, cash)
{
    const newpayment = {
        id: id,
        bank: bank,
        mobilepay: mobilepay,
        kreditkort: creditcard,
        kontant: cash
    };

    const response = await fetch(getFetchPrefix() + '/api/Payment/SetPayment', {
        method: "POST",
        body: JSON.stringify(newpayment),
        headers: {
            'Content-Type': 'application/json'
        }
    });

    if (!response.ok)
    {
        console.log("Error: " + response.statusText);
        return;
    }
}
