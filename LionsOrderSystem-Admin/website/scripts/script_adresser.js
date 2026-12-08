let body = document.querySelector('body')

function pageLoaded() {
    checkIfUserIsLoggedIn();
    showUsername();
    displayAddresses();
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
    displayAddresses();
}

function closeLogin()
{
    const modalLogin = document.getElementById("modal-login");
    modalLogin.classList.remove("active");
    showUsername();
    displayAddresses();
}

async function userLogin()
{
    sessionStorage.removeItem("login");
    showUsername();
    displayAddresses();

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
        displayAddresses();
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
    displayAddresses();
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

async function displayAddresses()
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

    const tableHeaderColumnAktiv = document.createElement("th");
    tableHeaderColumnAktiv.id = "center-text";
    tableHeaderColumnAktiv.textContent = "Aktiv";
    tableHeaderRow.appendChild(tableHeaderColumnAktiv);
    tableHeader.appendChild(tableHeaderRow);

    const tableHeaderColumnOmråde = document.createElement("th");
    tableHeaderColumnOmråde.id = "center-text";
    tableHeaderColumnOmråde.textContent = "Område";
    tableHeaderRow.appendChild(tableHeaderColumnOmråde);
    tableHeader.appendChild(tableHeaderRow);

    const tableHeaderColumnRute = document.createElement("th");
    tableHeaderColumnRute.id = "center-text";
    tableHeaderColumnRute.textContent = "Rute";
    tableHeaderRow.appendChild(tableHeaderColumnRute);
    tableHeader.appendChild(tableHeaderRow);

    const tableHeaderColumnBetegnelse = document.createElement("th");
    tableHeaderColumnBetegnelse.id = "left-text";
    tableHeaderColumnBetegnelse.textContent = "Betegnelse";
    tableHeaderRow.appendChild(tableHeaderColumnBetegnelse);
    tableHeader.appendChild(tableHeaderRow);

    const tableHeaderColumnCreate = document.createElement("th");
    tableHeaderRow.appendChild(tableHeaderColumnCreate);
    tableHeader.appendChild(tableHeaderRow);

    await fetch(getFetchPrefix() + '/api/Addresses/GetAllAddresses?onlyActive=false')
    .then(res => { return res.json(); })
    .then(data => data.forEach(data => {
        const tableBodyRow = document.createElement("tr");

        const tableBodyColumnAktiv = document.createElement("td");
        tableBodyColumnAktiv.id = "center-text";
        tableBodyColumnAktiv.textContent = data.x_aktiv == true ? "X" : "";
        tableBodyColumnAktiv.classList.add("active-id-" + data.id);
        tableBodyRow.appendChild(tableBodyColumnAktiv);

        const tableBodyColumnOmråde = document.createElement("td");
        tableBodyColumnOmråde.id = "center-text";
        tableBodyColumnOmråde.textContent = data.x_område;
        tableBodyRow.appendChild(tableBodyColumnOmråde);

        const tableBodyColumnRute = document.createElement("td");
        tableBodyColumnRute.id = "center-text";
        tableBodyColumnRute.textContent = data.x_rute;
        tableBodyRow.appendChild(tableBodyColumnRute);

        const tableBodyColumnBetegnelse = document.createElement("td");
        tableBodyColumnBetegnelse.id = "left-text";
        tableBodyColumnBetegnelse.textContent = data.betegnelse;
        tableBodyRow.appendChild(tableBodyColumnBetegnelse);

        const tableBodyColumnEdit = document.createElement("td");
        const editButton = document.createElement("button");
        editButton.textContent = "Ret";
        editButton.classList.add("edit-button");
        editButton.onclick = () => editAddress(data.id);
        tableBodyColumnEdit.appendChild(editButton);
        const copyButton = document.createElement("button");
        copyButton.textContent = data.x_aktiv ? "De-aktivér" : "Aktivér";
        copyButton.classList.add("activate-button");
        copyButton.onclick = () => activateAddress(data, copyButton);
        tableBodyColumnEdit.appendChild(copyButton);
        tableBodyRow.appendChild(tableBodyColumnEdit);

        tableBody.appendChild(tableBodyRow);
    }))
    .catch(error => console.log(error));
}

function editAddress(addressId)
{
    window.location.href = "adresse.html?mode=edit&id=" + addressId;
}

async function activateAddress(data, copyButton)
{
    data.x_aktiv = !data.x_aktiv;

    const response = await fetch(getFetchPrefix() + '/api/Addresses/ActivateAddress?id=' + data.id + "&activate=" + data.x_aktiv, {
        method: "POST"
    });

    if (!response.ok)
    {
        console.log("Error: " + response.statusText);
        return;
    }

    const tableBody = document.getElementById("table-body");
    var targetActiveCell = tableBody.getElementsByClassName("active-id-" + data.id)[0];
    targetActiveCell.textContent = data.x_aktiv == true ? "X" : "";
    
    copyButton.textContent = data.x_aktiv == true ? "De-aktivér" : "Aktivér";
}
