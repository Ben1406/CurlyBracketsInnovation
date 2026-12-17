let body = document.querySelector('body')

async function pageLoaded() {
    checkIfUserIsLoggedIn();
    showUsername();
    await fillProductList();
    await displayOrderline();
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
    displayOrderline();
}

function closeLogin()
{
    const modalLogin = document.getElementById("modal-login");
    modalLogin.classList.remove("active");
    showUsername();
    displayOrderline();
}

async function userLogin()
{
    sessionStorage.removeItem("login");
    showUsername();
    displayOrderline();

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
        displayOrderline();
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
    displayOrderline();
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

async function fillProductList()
{
    const products = document.getElementsByClassName("ord-productid")[0];
    products.innerHTML = "";

    await fetch(getFetchPrefix() + '/api/Products/GetAllActiveProducts')
    .then(res => { return res.json(); })
    .then(data => data.forEach(data => {
        const prodOption = document.createElement("option");
        prodOption.value = data.id;
        const span = document.createElement("span");
        span.textContent = "[" + data.id + "] " + data.beskrivelse;
        prodOption.appendChild(span);
        products.appendChild(prodOption);
    }));
}

async function displayOrderline()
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
    var paramMode = url.searchParams.get("mode");
    var paramOrderId = url.searchParams.get("orderid");
    var paramOrderlineId = url.searchParams.get("orderlineid");

    if (paramMode != "edit" && paramMode != "create")
    {
        orderForm.style.display = "none";
        return;
    }

    const title1 = document.getElementById("title1");
    var titleText = "";
    if (paramMode == "edit") titleText = "RET ORDRELINJE";
    if (paramMode == "create") titleText = "OPRET NY ORDRELINJE";
    title1.textContent = titleText;

    orderForm.style.display = "flex";

    const ordOrderId = document.getElementsByClassName("ord-orderid")[0];
    const ordOrderlineId = document.getElementsByClassName("ord-orderlineid")[0];
    const ordProductid = document.getElementsByClassName("ord-productid")[0];
    const ordQuantity = document.getElementsByClassName("ord-quantity")[0];

    if (paramMode == "create")
    {
        ordOrderId.value = paramOrderId,
        ordOrderId.disabled = true;
        ordOrderlineId.value = paramOrderlineId;
        ordOrderlineId.disabled = true;

        ordProductid.value = "";
        ordQuantity.value = 0;
    }

    if (paramMode == "edit")
    {
        await fetch(getFetchPrefix() + '/api/Orders/GetOrderlineById?ordreid=' + paramOrderId + "&ordrelinjeid=" + paramOrderlineId)
        .then(res => { return res.json(); })
        .then(data => {
            ordOrderId.value = data.ordreid;
            ordOrderId.disabled = true;
            ordOrderlineId.value = data.ordrelinjeid;
            ordOrderlineId.disabled = true;

            ordProductid.value = data.produktid;
            ordQuantity.value = data.antal;
        })
    }
}

async function saveOrderline()
{
    const ordOrderId = document.getElementsByClassName("ord-orderid")[0];
    const ordOrderlineId = document.getElementsByClassName("ord-orderlineid")[0];
    const ordProductid = document.getElementsByClassName("ord-productid")[0];
    const ordQuantity = document.getElementsByClassName("ord-quantity")[0];

    if (ordQuantity.value < 0)
    {
        alert("Mangler antal");
        return;
    }

    var description = "";
    var description2 = "";
    var normalPrice = 0;
    var offerPrice = 0;
    var offerMinimumPieces = 0;
    var totalPrice = 0;

    const orderId = ordOrderId.value
    const orderlineId = ordOrderlineId.value
    const productId = ordProductid.value;
    const quantity = ordQuantity.value;

    await fetch(getFetchPrefix() + '/api/Products/GetProductById/' + productId)
    .then(res => { return res.json(); })
    .then(productItem => {
        description = productItem.beskrivelse,
        description2 = productItem.beskrivelse2,
        normalPrice = productItem.normalprisperstyk,
        offerPrice = productItem.tilbudsprisperstyk,
        offerMinimumPieces = productItem.tilbudminstyk
    });

    if (offerPrice <= 0 || offerMinimumPieces <= 0)
    {
        totalPrice = quantity * normalPrice;
    } else if (quantity < offerMinimumPieces) {
        totalPrice = quantity * normalPrice;
    } else {
        totalPrice = quantity * offerPrice;
    }

    const orderline = {
        ordreid: orderId,
        ordrelinjeid: orderlineId,
        produktid: productId,
        produktbeskrivelse: description,
        produktbeskrivelse2: description2,
        antal: quantity,
        normalprisperstyk: normalPrice,
        tilbudsprisperstyk: offerPrice,
        tilbudminstyk: offerMinimumPieces,
        totalpris: totalPrice
    };

    var url_string = window.location.href;
    var url = new URL(url_string);
    var paramMode = url.searchParams.get("mode");

    if (paramMode == "edit")
    {
        await postOrderline(orderline, '/api/Orders/ModifyOrderline');
    }

    if (paramMode == "create")
    {
        await postOrderline(orderline, '/api/Orders/SetNewOrderLine');
    }

    window.location.href = "ordre.html?mode=edit&id=" + orderId;
}

async function postOrderline(orderline, url)
{
    const response = await fetch(getFetchPrefix() + url , {
        method: "POST",
        body: JSON.stringify(orderline),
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
