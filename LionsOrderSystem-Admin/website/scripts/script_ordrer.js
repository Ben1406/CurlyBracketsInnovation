let body = document.querySelector('body')

function pageLoaded() {
    checkIfUserIsLoggedIn();
    showUsername();
    displayOrders();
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
    displayOrders();
}

function closeLogin()
{
    const modalLogin = document.getElementById("modal-login");
    modalLogin.classList.remove("active");
    showUsername();
    displayOrders();
}

async function userLogin()
{
    sessionStorage.removeItem("login");
    showUsername();
    displayOrders();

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
        displayOrders();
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
    displayOrders();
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

async function displayOrders()
{
    const tableHeader = document.getElementById("table-header");
    tableHeader.innerHTML = "";
    const tableBody = document.getElementById("table-body");
    tableBody.innerHTML = "";

    const login = JSON.parse(sessionStorage.getItem("login")) || [];
    if (login.length == 0 || login[0].navn.length == 0)
    {
        return;
    }

    const tableHeaderRow = document.createElement("tr");
    const tableHeaderColumnId = document.createElement("th");
    tableHeaderColumnId.id = "left-text";
    tableHeaderColumnId.textContent = "Id";
    tableHeaderRow.appendChild(tableHeaderColumnId);
    tableHeader.appendChild(tableHeaderRow);

    const tableHeaderColumnBestillingsdato = document.createElement("th");
    tableHeaderColumnBestillingsdato.id = "left-text";
    tableHeaderColumnBestillingsdato.textContent = "Bestil.dato";
    tableHeaderRow.appendChild(tableHeaderColumnBestillingsdato);
    tableHeader.appendChild(tableHeaderRow);

    const tableHeaderColumnAdresse = document.createElement("th");
    tableHeaderColumnAdresse.id = "left-text";
    tableHeaderColumnAdresse.textContent = "Adresse";
    tableHeaderRow.appendChild(tableHeaderColumnAdresse);
    tableHeader.appendChild(tableHeaderRow);

    const tableHeaderColumnLeveringsmetode = document.createElement("th");
    tableHeaderColumnLeveringsmetode.id = "left-text";
    tableHeaderColumnLeveringsmetode.textContent = "Levering";
    tableHeaderRow.appendChild(tableHeaderColumnLeveringsmetode);
    tableHeader.appendChild(tableHeaderRow);

    const tableHeaderColumnBetalingsmetode = document.createElement("th");
    tableHeaderColumnBetalingsmetode.id = "left-text";
    tableHeaderColumnBetalingsmetode.textContent = "Betaling";
    tableHeaderRow.appendChild(tableHeaderColumnBetalingsmetode);
    tableHeader.appendChild(tableHeaderRow);

    const tableHeaderColumnBetalingsdato = document.createElement("th");
    tableHeaderColumnBetalingsdato.id = "left-text";
    tableHeaderColumnBetalingsdato.textContent = "Betal.dato";
    tableHeaderRow.appendChild(tableHeaderColumnBetalingsdato);
    tableHeader.appendChild(tableHeaderRow);

    const tableHeaderColumnTotalpris = document.createElement("th");
    tableHeaderColumnTotalpris.id = "right-text";
    tableHeaderColumnTotalpris.textContent = "Beløb";
    tableHeaderRow.appendChild(tableHeaderColumnTotalpris);
    tableHeader.appendChild(tableHeaderRow);

    const tableHeaderColumnCreate = document.createElement("th");
    tableHeaderRow.appendChild(tableHeaderColumnCreate);
    tableHeader.appendChild(tableHeaderRow);

    await fetch(getFetchPrefix() + '/api/Orders/GetAllOrders?onlyNotPayed=false')
    .then(res => { return res.json(); })
    .then(data => data.slice().reverse().forEach(data => {
        const tableBodyRow = document.createElement("tr");

        const tableBodyColumnId = document.createElement("td");
        tableBodyColumnId.id = "left-text";
        tableBodyColumnId.textContent = data.ordreid;
        tableBodyRow.appendChild(tableBodyColumnId);

        const bestillingsdatoFormat = dateFns.format(data.bestillingsdato, "d/M/yy");
        const tableBodyColumnBestillingsdato = document.createElement("td");
        tableBodyColumnBestillingsdato.id = "center-text";
        tableBodyColumnBestillingsdato.textContent = bestillingsdatoFormat;
        tableBodyRow.appendChild(tableBodyColumnBestillingsdato);

        const tableBodyColumnAdresse = document.createElement("td");
        tableBodyColumnAdresse.id = "left-text";
        tableBodyColumnAdresse.textContent = data.adresse;
        tableBodyRow.appendChild(tableBodyColumnAdresse);

        const tableBodyColumnLeveringsmetode = document.createElement("td");
        tableBodyColumnLeveringsmetode.id = "left-text";
        tableBodyColumnLeveringsmetode.textContent = data.leveringsmetode;
        tableBodyRow.appendChild(tableBodyColumnLeveringsmetode);

        const tableBodyColumnBetalingsmetode = document.createElement("td");
        tableBodyColumnBetalingsmetode.id = "left-text";
        tableBodyColumnBetalingsmetode.textContent = data.betalingsmetode;
        tableBodyRow.appendChild(tableBodyColumnBetalingsmetode);

        const betalingsdatoFormat = data.betalingsdato > "2000-01-01" ? dateFns.format(data.betalingsdato, "d/M/yy") : "";
        const tableBodyColumnBetalingsdato = document.createElement("td");
        tableBodyColumnBetalingsdato.id = "center-text";
        tableBodyColumnBetalingsdato.textContent = betalingsdatoFormat;
        tableBodyRow.appendChild(tableBodyColumnBetalingsdato);

        const tableBodyColumnTotalpris = document.createElement("td");
        tableBodyColumnTotalpris.id = "center-text";
        tableBodyColumnTotalpris.textContent = data.totalpris;
        tableBodyRow.appendChild(tableBodyColumnTotalpris);

        const tableBodyColumnEdit = document.createElement("td");
        const editButton = document.createElement("button");
        editButton.textContent = "Ret";
        editButton.classList.add("edit-button");
        editButton.onclick = () => editOrder(data.ordreid);
        tableBodyColumnEdit.appendChild(editButton);
        const deleteButton = document.createElement("button");
        deleteButton.textContent = "Slet";
        deleteButton.classList.add("delete-button");
        deleteButton.onclick = () => deleteOrder(data.ordreid);
        tableBodyColumnEdit.appendChild(deleteButton);
        tableBodyRow.appendChild(tableBodyColumnEdit);

        tableBody.appendChild(tableBodyRow);
    }))
    .catch(error => console.log(error));
}

function editOrder(orderId)
{
    window.location.href = "ordre.html?mode=edit&id=" + orderId;
}

async function deleteOrder(orderId)
{
    if (!confirm("Er du sikker på, at du vil slette ordren?")) return;

    const response = await fetch(getFetchPrefix() + '/api/Orders/DeleteOrderById?ordreid=' + orderId, {
        method: "DELETE"
    });

    if (!response.ok)
    {
        console.log("Error: " + response.statusText);
        return;
    }

    displayOrders();
}
