let body = document.querySelector('body')

function pageLoaded() {
    checkIfUserIsLoggedIn();
    showUsername();
    displayAddress();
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
    displayAddress();
}

function closeLogin()
{
    const modalLogin = document.getElementById("modal-login");
    modalLogin.classList.remove("active");
    showUsername();
    displayProduct();
}

async function userLogin()
{
    sessionStorage.removeItem("login");
    showUsername();
    displayAddress();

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
        displayAddress();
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
    displayAddress();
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

async function displayAddress()
{
    const productForm = document.getElementById("address-form");

    const login = JSON.parse(sessionStorage.getItem("login")) || [];
    if (login.length == 0 || login[0].navn.length == 0)
    {
        productForm.style.display = "none";
        return;
    }

    var url_string = window.location.href;
    var url = new URL(url_string);
    var paramMode = url.searchParams.get("mode");
    var paramId = url.searchParams.get("id");

    if (paramMode != "edit" && paramMode != "copy" && paramMode != "create")
    {
        productForm.style.display = "none";
        return;
    }

    productForm.style.display = "flex";

    const addrId = document.getElementsByClassName("addr-id")[0];
    const addrAktiv = document.getElementsByClassName("addr-aktiv")[0];
    const addrOmråde = document.getElementsByClassName("addr-område")[0];
    const addrRute = document.getElementsByClassName("addr-rute")[0];
    const addrBetegnelse = document.getElementsByClassName("addr-betegnelse")[0];

    try {
        await fetch(getFetchPrefix() + '/api/Addresses/GetAddressById/' + paramId)
        .then(res => { return res.json(); })
        .then(data => {
            addrId.value = data.id;
            addrId.disabled = true;
            addrBetegnelse.value = data.betegnelse;
            addrBetegnelse.disabled = true;

            addrAktiv.checked = data.x_aktiv ?? false;
            addrOmråde.value = data.x_område;
            addrRute.value = data.x_rute;
        })
    } catch (error) {
        productForm.style.display = "none";
        return;
    }
}

async function saveAddress()
{
    const addrId = document.getElementsByClassName("addr-id")[0];
    const addrAktiv = document.getElementsByClassName("addr-aktiv")[0];
    const addrOmråde = document.getElementsByClassName("addr-område")[0];
    const addrRute = document.getElementsByClassName("addr-rute")[0];

    const address = {
        id: addrId.value,
        x_aktiv: addrAktiv.checked ?? false,
        x_område: addrOmråde.value === '' ? null : addrOmråde.value,
        x_rute: addrRute.value === '' ? null : addrRute.value
    };

    await postAddress(address);

    window.location.href = "adresser.html";
}

async function postAddress(address)
{
    const response = await fetch(getFetchPrefix() + '/api/Addresses/ModifyAddress', {
        method: "POST",
        body: JSON.stringify(address),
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
