let body = document.querySelector('body')

async function pageLoaded() {
    checkIfUserIsLoggedIn();
    showUsername();
    await fillLogoList();
    await displayProduct();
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
    displayProduct();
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
    displayProduct();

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
        displayProduct();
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
    displayProduct();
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

async function displayProduct()
{
    const productForm = document.getElementById("product-form");
    const logoForm = document.getElementById("logo-form");

    const login = JSON.parse(sessionStorage.getItem("login")) || [];
    if (login.length == 0 || login[0].navn.length == 0)
    {
        productForm.style.display = "none";
        logoForm.style.display = "none";
        return;
    }

    var url_string = window.location.href;
    var url = new URL(url_string);
    var paramMode = url.searchParams.get("mode");
    var paramId = url.searchParams.get("id");

    if (paramMode != "edit" && paramMode != "copy" && paramMode != "create")
    {
        productForm.style.display = "none";
        logoForm.style.display = "none";
        return;
    }

    productForm.style.display = "flex";
    logoForm.style.display = "block";

    const title1 = document.getElementById("title1");
    var titleText = "";
    if (paramMode == "edit") titleText = "RET PRODUKT";
    if (paramMode == "copy") titleText = "KOPIER PRODUKT";
    if (paramMode == "create") titleText = "OPRET NYT PRODUKT";
    title1.textContent = titleText;

    const prodId = document.getElementsByClassName("prod-id")[0];
    const prodAktiv = document.getElementsByClassName("prod-aktiv")[0];
    const prodUdsolgt = document.getElementsByClassName("prod-udsolgt")[0];
    const prodIkkeFrigivet = document.getElementsByClassName("prod-ikkefrigivet")[0];
    const prodGruppenavn = document.getElementsByClassName("prod-gruppenavn")[0];
    const prodBilledenavn = document.getElementsByClassName("prod-billedenavn")[0];
    const prodBeskrivelse = document.getElementsByClassName("prod-beskrivelse")[0];
    const prodBeskrivelse2 = document.getElementsByClassName("prod-beskrivelse2")[0];
    const prodKortnavn = document.getElementsByClassName("prod-kortnavn")[0];
    const prodNormalprisperstyk = document.getElementsByClassName("prod-normalprisperstyk")[0];
    const prodTilbudsprisperstyk = document.getElementsByClassName("prod-tilbudsprisperstyk")[0];
    const prodTilbudminstyk = document.getElementsByClassName("prod-tilbudminstyk")[0];
    const prodVægtperstyk = document.getElementsByClassName("prod-vægtperstyk")[0];

    if (paramMode == "create")
    {
        prodId.value = "";
        prodAktiv.checked = false;
        prodUdsolgt.checked = false;
        prodIkkeFrigivet.checked = false;
        prodGruppenavn.value = "";
        prodBilledenavn.value = "";
        prodBeskrivelse.value = "";
        prodBeskrivelse2.value = "";
        prodKortnavn.value = "";
        prodNormalprisperstyk.value = 0;
        prodTilbudsprisperstyk.value = 0;
        prodTilbudminstyk.value = 0;
        prodVægtperstyk.value = 0;
    }

    if (paramMode == "edit" || paramMode == "copy")
    {
        await fetch(getFetchPrefix() + '/api/Products/GetProductById/' + paramId)
        .then(res => { return res.json(); })
        .then(data => {
            if (paramMode == "copy")
            {
                prodId.value = "";
                prodId.disabled = false;
            }
            if (paramMode == "edit")
            {
                prodId.value = data.id;
                prodId.disabled = true;
            }
            prodAktiv.checked = data.aktiv;
            prodUdsolgt.checked = data.udsolgt;
            prodIkkeFrigivet.checked = data.ikkefrigivet;
            prodGruppenavn.value = data.gruppenavn;
            prodBilledenavn.value = data.billedenavn;
            prodBeskrivelse.value = data.beskrivelse;
            prodBeskrivelse2.value = data.beskrivelse2;
            prodKortnavn.value = data.kortnavn;
            prodNormalprisperstyk.value = data.normalprisperstyk;
            prodTilbudsprisperstyk.value = data.tilbudsprisperstyk;
            prodTilbudminstyk.value = data.tilbudminstyk;
            prodVægtperstyk.value = data.vægtperstyk;

            displayProductLogo();
        })
    }
}

async function displayProductLogo()
{
    const productLogo = document.getElementsByClassName("product-logo")[0];
    const prodBilledenavn = document.getElementsByClassName("prod-billedenavn")[0];
    const imageName = prodBilledenavn.value;

    productLogo.src = "https://lcvinderup.dk/website/images/" + imageName;
}

async function fillLogoList()
{
    const prodBilledenavn = document.getElementsByClassName("prod-billedenavn")[0];
    prodBilledenavn.innerHTML = "";

    await fetch(getFetchPrefix() + '/api/Files/GetListOfImageFiles')
    .then(res => { return res.json(); })
    .then(data => data.forEach(data => {
        const logoOption = document.createElement("option");
        logoOption.value = data.name;
        const span = document.createElement("span");
        span.textContent = data.name;
        logoOption.appendChild(span);
        prodBilledenavn.appendChild(logoOption);
    }));
}

async function saveProduct()
{
    const prodId = document.getElementsByClassName("prod-id")[0];
    const prodAktiv = document.getElementsByClassName("prod-aktiv")[0];
    const prodUdsolgt = document.getElementsByClassName("prod-udsolgt")[0];
    const prodIkkeFrigivet = document.getElementsByClassName("prod-ikkefrigivet")[0];
    const prodGruppenavn = document.getElementsByClassName("prod-gruppenavn")[0];
    const prodBilledenavn = document.getElementsByClassName("prod-billedenavn")[0];
    const prodBeskrivelse = document.getElementsByClassName("prod-beskrivelse")[0];
    const prodBeskrivelse2 = document.getElementsByClassName("prod-beskrivelse2")[0];
    const prodKortnavn = document.getElementsByClassName("prod-kortnavn")[0];
    const prodNormalprisperstyk = document.getElementsByClassName("prod-normalprisperstyk")[0];
    const prodTilbudsprisperstyk = document.getElementsByClassName("prod-tilbudsprisperstyk")[0];
    const prodTilbudminstyk = document.getElementsByClassName("prod-tilbudminstyk")[0];
    const prodVægtperstyk = document.getElementsByClassName("prod-vægtperstyk")[0];

    if (prodId.value.length == 0)
    {
        alert("Mangler produkt id");
        return;
    }

    if (prodGruppenavn.value.length == 0)
    {
        alert("Mangler gruppe navn");
        return;
    }

    if (prodBeskrivelse.value.length == 0)
    {
        alert("Mangler produkt beskrivelse");
        return;
    }

    if (prodKortnavn.value.length == 0)
    {
        alert("Mangler kort navn");
        return;
    }

    if (prodNormalprisperstyk.value <= 0)
    {
        alert("Mangler produkt normalpris pr. styk");
        return;
    }

    const product = {
        id: prodId.value,
        aktiv: prodAktiv.checked ?? false,
        udsolgt: prodUdsolgt.checked ?? false,
        ikkefrigivet: prodIkkeFrigivet.checked ?? false,
        gruppenavn: prodGruppenavn.value ?? "",
        billedenavn: prodBilledenavn.value ?? "",
        beskrivelse: prodBeskrivelse.value ?? "",
        beskrivelse2: prodBeskrivelse2.value ?? "",
        kortnavn: prodKortnavn.value ?? "",
        normalprisperstyk: prodNormalprisperstyk.value ?? 0,
        tilbudsprisperstyk: prodTilbudsprisperstyk.value ?? 0,
        tilbudminstyk: prodTilbudminstyk.value ?? 0,
        vægtperstyk: prodVægtperstyk.value ?? 0,
        slettet: false
    };

    var url_string = window.location.href;
    var url = new URL(url_string);
    var paramMode = url.searchParams.get("mode");

    if (paramMode == "edit")
    {
        await postProduct(product, '/api/Products/ModifyProduct');
    }

    if (paramMode == "copy" || paramMode == "create")
    {
        await postProduct(product, '/api/Products/CreateProduct');
    }

    window.location.href = "produkter.html";
}

async function postProduct(product, url)
{
    const response = await fetch(getFetchPrefix() + url, {
        method: "POST",
        body: JSON.stringify(product),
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
