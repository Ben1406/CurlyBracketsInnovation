let body = document.querySelector('body')

function pageLoaded() {
    checkIfUserIsLoggedIn();
    showUsername();
    displayOrder();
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
    displayOrder();
}

function closeLogin()
{
    const modalLogin = document.getElementById("modal-login");
    modalLogin.classList.remove("active");
    showUsername();
    displayOrder();
}

async function userLogin()
{
    sessionStorage.removeItem("login");
    showUsername();
    displayOrder();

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
        displayOrder();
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
    displayOrder();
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

async function displayOrder()
{
    const orderForm = document.getElementById("order-form");

    const login = JSON.parse(sessionStorage.getItem("login")) || [];
    if (login.length == 0 || login[0].navn.length == 0)
    {
        orderForm.style.display = "none";
        return;
    }

    var url_string = window.location.href;
    var url = new URL(url_string);
    var paramId = url.searchParams.get("id");

    orderForm.style.display = "flex";

    const ordId = document.getElementsByClassName("ord-id")[0];
    const ordOrderdate = document.getElementsByClassName("ord-orderdate")[0];
    const ordPaymentdate = document.getElementsByClassName("ord-paymentdate")[0];
    const ordName = document.getElementsByClassName("ord-name")[0];
    const ordAddress = document.getElementsByClassName("ord-address")[0];
    const ordPhone = document.getElementsByClassName("ord-phone")[0];
    const ordMail = document.getElementsByClassName("ord-mail")[0];
    const ordDelivery = document.getElementsByClassName("ord-delivery")[0];
    const ordPayment = document.getElementsByClassName("ord-payment")[0];
    const ordNote = document.getElementsByClassName("ord-note")[0];
    const ordTotalprice = document.getElementsByClassName("ord-totalprice")[0];

    try {
        await fetch(getFetchPrefix() + '/api/Orders/GetOrderById/' + paramId)
        .then(res => { return res.json(); })
        .then(data => {
            ordId.value = data.ordreid;
            ordId.disabled = true;

            ordOrderdate.value = dateFns.format(data.bestillingsdato, "yyyy-MM-dd");
            ordPaymentdate.value = data.betalingsdato > "2000-01-01" ? dateFns.format(data.betalingsdato, "yyyy-MM-dd") : null;
            ordName.value = data.navn;
            ordAddress.value = data.adresse;
            ordPhone.value = data.telefon;
            ordMail.value = data.mail;
            ordDelivery.value = data.leveringsmetode;
            ordPayment.value = data.betalingsmetode;
            ordNote.value = data.note;
            ordTotalprice.value = data.totalpris;
        })
    } catch (error) {
        //orderForm.style.display = "none";
        return;
    }
}

async function saveOrder()
{
    const ordId = document.getElementsByClassName("ord-id")[0];
    const ordOrderdate = document.getElementsByClassName("ord-orderdate")[0];
    const ordPaymentdate = document.getElementsByClassName("ord-paymentdate")[0];
    const ordName = document.getElementsByClassName("ord-name")[0];
    const ordAddress = document.getElementsByClassName("ord-address")[0];
    const ordPhone = document.getElementsByClassName("ord-phone")[0];
    const ordMail = document.getElementsByClassName("ord-mail")[0];
    const ordDelivery = document.getElementsByClassName("ord-delivery")[0];
    const ordPayment = document.getElementsByClassName("ord-payment")[0];
    const ordNote = document.getElementsByClassName("ord-note")[0];
    const ordTotalprice = document.getElementsByClassName("ord-totalprice")[0];

    if (ordName.value.length == 0)
    {
        alert("Mangler navn");
        return;
    }

    if (ordAddress.value.length == 0)
    {
        alert("Mangler adresse");
        return;
    }

    if (ordTotalprice.value < 0)
    {
        alert("Mangler totalpris");
        return;
    }

    const order = {
        ordreid: ordId.value,
        bestillingsdato: ordOrderdate.value,
        betalingsdato: ordPaymentdate.value > "2001-01-01" ? ordPaymentdate.value : null,
        navn: ordName.value ?? "",
        adresse: ordAddress.value ?? "",
        telefon: ordPhone.value ?? "",
        mail: ordMail.value ?? "",
        leveringsmetode: ordDelivery.value ?? "",
        betalingsmetode: ordPayment.value ?? "",
        note: ordNote.value ?? "",
        totalpris: ordTotalprice.value ?? 0,
        slettet: false
    };

    await postOrder(order);

    window.location.href = "ordrer.html";
}

async function postOrder(order)
{
    const response = await fetch(getFetchPrefix() + '/api/Orders/ModifyOrder', {
        method: "POST",
        body: JSON.stringify(order),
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
