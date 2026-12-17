let body = document.querySelector('body')

async function pageLoaded() {
    checkIfUserIsLoggedIn();
    showUsername();
    displayTeamPlan();
    displayAreaPlan();
    displayDrivePlan();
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
    displayTeamPlan();
    displayAreaPlan();
    displayDrivePlan();
}

function closeLogin()
{
    const modalLogin = document.getElementById("modal-login");
    modalLogin.classList.remove("active");
    showUsername();
    displayTeamPlan();
    displayAreaPlan();
    displayDrivePlan();
}

async function userLogin()
{
    sessionStorage.removeItem("login");
    showUsername();
    displayTeamPlan();
    displayAreaPlan();
    displayDrivePlan();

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
        displayTeamPlan();
        displayAreaPlan();
        displayDrivePlan();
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
    displayTeamPlan();
    displayAreaPlan();
    displayDrivePlan();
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

async function displayTeamPlan()
{
    const teamHeader = document.getElementById("team-header");
    teamHeader.innerHTML = "";
    const teamBody = document.getElementById("team-body");
    teamBody.innerHTML = "";

    const login = JSON.parse(sessionStorage.getItem("login")) || [];
    if (login.length == 0 || login[0].navn.length == 0)
    {
        return;
    }

    const teamHeaderRow = document.createElement("tr");

    const teamHeaderColumnId = document.createElement("th");
    teamHeaderColumnId.id = "left-text";
    teamHeaderColumnId.textContent = "Hold Id";
    teamHeaderRow.appendChild(teamHeaderColumnId);

    const teamHeaderColumnChauffør = document.createElement("th");
    teamHeaderColumnChauffør.id = "left-text";
    teamHeaderColumnChauffør.textContent = "Chauffør";
    teamHeaderRow.appendChild(teamHeaderColumnChauffør);

    const teamHeaderColumnTelefon = document.createElement("th");
    teamHeaderColumnTelefon.id = "left-text";
    teamHeaderColumnTelefon.textContent = "Telefon";
    teamHeaderRow.appendChild(teamHeaderColumnTelefon);

    const teamHeaderColumnLast = document.createElement("th");
    teamHeaderColumnLast.id = "center-text";
    teamHeaderColumnLast.textContent = "Last (kg)";
    teamHeaderRow.appendChild(teamHeaderColumnLast);

    const teamHeaderColumnHjælpere = document.createElement("th");
    teamHeaderColumnHjælpere.id = "left-text";
    teamHeaderColumnHjælpere.textContent = "Hjælpere";
    teamHeaderRow.appendChild(teamHeaderColumnHjælpere);

    const teamHeaderColumnRuteA = document.createElement("th");
    teamHeaderColumnRuteA.id = "center-text";
    teamHeaderColumnRuteA.textContent = "Rute A";
    teamHeaderRow.appendChild(teamHeaderColumnRuteA);

    const teamHeaderColumnRuteB = document.createElement("th");
    teamHeaderColumnRuteB.id = "center-text";
    teamHeaderColumnRuteB.textContent = "Rute B";
    teamHeaderRow.appendChild(teamHeaderColumnRuteB);

    const teamHeaderColumnRuteC = document.createElement("th");
    teamHeaderColumnRuteC.id = "center-text";
    teamHeaderColumnRuteC.textContent = "Rute C";
    teamHeaderRow.appendChild(teamHeaderColumnRuteC);

    const teamHeaderColumnRuteD = document.createElement("th");
    teamHeaderColumnRuteD.id = "center-text";
    teamHeaderColumnRuteD.textContent = "Rute D";
    teamHeaderRow.appendChild(teamHeaderColumnRuteD);

    const teamHeaderColumnRuteE = document.createElement("th");
    teamHeaderColumnRuteE.id = "center-text";
    teamHeaderColumnRuteE.textContent = "Rute E";
    teamHeaderRow.appendChild(teamHeaderColumnRuteE);

    const teamHeaderColumnRuteF = document.createElement("th");
    teamHeaderColumnRuteF.id = "center-text";
    teamHeaderColumnRuteF.textContent = "Rute F";
    teamHeaderRow.appendChild(teamHeaderColumnRuteF);

    const teamHeaderColumnOrdrevægt = document.createElement("th");
    teamHeaderColumnOrdrevægt.id = "right-text";
    teamHeaderColumnOrdrevægt.textContent = "Total (kg)";
    teamHeaderRow.appendChild(teamHeaderColumnOrdrevægt);

    const teamHeaderColumnCreate = document.createElement("th");
    teamHeaderColumnCreate.classList.add("th-button");
    const createButton = document.createElement("button");
    createButton.textContent = "OPRET NY";
    createButton.classList.add("create-button");
    createButton.onclick = () => createTeam();
    teamHeaderColumnCreate.appendChild(createButton);
    teamHeaderRow.appendChild(teamHeaderColumnCreate);

    teamHeader.appendChild(teamHeaderRow);

    await fetch(getFetchPrefix() + '/api/Teams/GetAllTeams')
    .then(res => { return res.json(); })
    .then(data => data.forEach(data => {
        const teamBodyRow = document.createElement("tr");

        const teamBodyColumnId = document.createElement("td");
        teamBodyColumnId.id = "left-text";
        teamBodyColumnId.textContent = data.id;
        teamBodyRow.appendChild(teamBodyColumnId);

        const teamBodyColumnChauffør = document.createElement("td");
        teamBodyColumnChauffør.id = "left-text";
        teamBodyColumnChauffør.textContent = data.chauffør;
        teamBodyRow.appendChild(teamBodyColumnChauffør);

        const teamBodyColumnTelefon = document.createElement("td");
        teamBodyColumnTelefon.id = "center-text";
        teamBodyColumnTelefon.textContent = data.telefon;
        teamBodyRow.appendChild(teamBodyColumnTelefon);

        const teamBodyColumnLast = document.createElement("td");
        teamBodyColumnLast.id = "center-text";
        teamBodyColumnLast.textContent = data.last;
        teamBodyRow.appendChild(teamBodyColumnLast);

        const teamBodyColumnHjælpere= document.createElement("td");
        teamBodyColumnHjælpere.id = "left-text";
        teamBodyColumnHjælpere.textContent = data.hjælpere;
        teamBodyRow.appendChild(teamBodyColumnHjælpere);

        const teamBodyColumnRuteA = document.createElement("td");
        teamBodyColumnRuteA.id = "center-text";
        teamBodyColumnRuteA.textContent = data.rute_a;
        teamBodyRow.appendChild(teamBodyColumnRuteA);

        const teamBodyColumnRuteB = document.createElement("td");
        teamBodyColumnRuteB.id = "center-text";
        teamBodyColumnRuteB.textContent = data.rute_b;
        teamBodyRow.appendChild(teamBodyColumnRuteB);

        const teamBodyColumnRuteC = document.createElement("td");
        teamBodyColumnRuteC.id = "center-text";
        teamBodyColumnRuteC.textContent = data.rute_c;
        teamBodyRow.appendChild(teamBodyColumnRuteC);

        const teamBodyColumnRuteD = document.createElement("td");
        teamBodyColumnRuteD.id = "center-text";
        teamBodyColumnRuteD.textContent = data.rute_d;
        teamBodyRow.appendChild(teamBodyColumnRuteD);

        const teamBodyColumnRuteE = document.createElement("td");
        teamBodyColumnRuteE.id = "center-text";
        teamBodyColumnRuteE.textContent = data.rute_e;
        teamBodyRow.appendChild(teamBodyColumnRuteE);

        const teamBodyColumnRuteF = document.createElement("td");
        teamBodyColumnRuteF.id = "center-text";
        teamBodyColumnRuteF.textContent = data.rute_f;
        teamBodyRow.appendChild(teamBodyColumnRuteF);

        const teamBodyColumnOrdrevægt = document.createElement("td");
        teamBodyColumnOrdrevægt.id = "right-text";
        teamBodyColumnOrdrevægt.textContent = data.ordrevægt / 1000;
        teamBodyRow.appendChild(teamBodyColumnOrdrevægt);

        const teamBodyColumnEdit = document.createElement("td");
        const editButton = document.createElement("button");
        editButton.textContent = "Ret";
        editButton.classList.add("edit-button");
        editButton.onclick = () => editTeam(data.id);
        teamBodyColumnEdit.appendChild(editButton);
        const deleteButton = document.createElement("button");
        deleteButton.textContent = "Slet";
        deleteButton.classList.add("delete-button");
        deleteButton.onclick = () => deleteTeam(data.id);
        teamBodyColumnEdit.appendChild(deleteButton);
        teamBodyRow.appendChild(teamBodyColumnEdit);

        teamBody.appendChild(teamBodyRow);
    }))
    .catch(error => console.log(error));
}

function editTeam(teamId)
{
    window.location.href = "hold.html?mode=edit&id=" + teamId;
}

async function deleteTeam(teamId)
{
    if (!confirm("Er du sikker på, at du vil slette holdet?")) return;

    const response = await fetch(getFetchPrefix() + '/api/Teams/DeleteTeamById?id=' + teamId, {
        method: "DELETE"
    });

    if (!response.ok)
    {
        console.log("Error: " + response.statusText);
        return;
    }

    displayTeamPlan();
    displayAreaPlan();
}

function createTeam()
{
    window.location.href = "hold.html?mode=create";
}

async function displayAreaPlan()
{
    const areaHeader = document.getElementById("area-header");
    areaHeader.innerHTML = "";
    const areaBody = document.getElementById("area-body");
    areaBody.innerHTML = "";

    const login = JSON.parse(sessionStorage.getItem("login")) || [];
    if (login.length == 0 || login[0].navn.length == 0)
    {
        return;
    }

    const areaHeaderRow = document.createElement("tr");

    const areaHeaderColumnOmråde = document.createElement("th");
    areaHeaderColumnOmråde.id = "left-text";
    areaHeaderColumnOmråde.textContent = "Område";
    areaHeaderRow.appendChild(areaHeaderColumnOmråde);
    areaHeader.appendChild(areaHeaderRow);

    const areaHeaderColumnVejnavn = document.createElement("th");
    areaHeaderColumnVejnavn.id = "left-text";
    areaHeaderColumnVejnavn.textContent = "Vejnavn";
    areaHeaderRow.appendChild(areaHeaderColumnVejnavn);
    areaHeader.appendChild(areaHeaderRow);

    const areaHeaderColumnProdukt1 = document.createElement("th");
    areaHeaderColumnProdukt1.id = "left-text";
    areaHeaderColumnProdukt1.textContent = "Prod.1";
    areaHeaderRow.appendChild(areaHeaderColumnProdukt1);
    areaHeader.appendChild(areaHeaderRow);

    const areaHeaderColumnProdukt2 = document.createElement("th");
    areaHeaderColumnProdukt2.id = "left-text";
    areaHeaderColumnProdukt2.textContent = "Prod.2";
    areaHeaderRow.appendChild(areaHeaderColumnProdukt2);
    areaHeader.appendChild(areaHeaderRow);

    const areaHeaderColumnProdukt3 = document.createElement("th");
    areaHeaderColumnProdukt3.id = "left-text";
    areaHeaderColumnProdukt3.textContent = "Prod.3";
    areaHeaderRow.appendChild(areaHeaderColumnProdukt3);
    areaHeader.appendChild(areaHeaderRow);

    const areaHeaderColumnProdukt4 = document.createElement("th");
    areaHeaderColumnProdukt4.id = "left-text";
    areaHeaderColumnProdukt4.textContent = "Prod.4";
    areaHeaderRow.appendChild(areaHeaderColumnProdukt4);
    areaHeader.appendChild(areaHeaderRow);

    const areaHeaderColumnProdukt5 = document.createElement("th");
    areaHeaderColumnProdukt5.id = "left-text";
    areaHeaderColumnProdukt5.textContent = "Prod.5";
    areaHeaderRow.appendChild(areaHeaderColumnProdukt5);
    areaHeader.appendChild(areaHeaderRow);

    const areaHeaderColumnSamletantal = document.createElement("th");
    areaHeaderColumnSamletantal.id = "right-text";
    areaHeaderColumnSamletantal.textContent = "Antal";
    areaHeaderRow.appendChild(areaHeaderColumnSamletantal);
    areaHeader.appendChild(areaHeaderRow);

    const areaHeaderColumnSamletvægt = document.createElement("th");
    areaHeaderColumnSamletvægt.id = "right-text";
    areaHeaderColumnSamletvægt.textContent = "Vægt";
    areaHeaderRow.appendChild(areaHeaderColumnSamletvægt);
    areaHeader.appendChild(areaHeaderRow);

    const areaHeaderColumnRute = document.createElement("th");
    areaHeaderColumnRute.id = "right-text";
    areaHeaderColumnRute.textContent = "Rute";
    areaHeaderRow.appendChild(areaHeaderColumnRute);
    areaHeader.appendChild(areaHeaderRow);

    const areaHeaderColumnChauffør = document.createElement("th");
    areaHeaderColumnChauffør.id = "left-text";
    areaHeaderColumnChauffør.textContent = "Chauffør";
    areaHeaderRow.appendChild(areaHeaderColumnChauffør);
    areaHeader.appendChild(areaHeaderRow);

    const areaHeaderColumnHjælpere = document.createElement("th");
    areaHeaderColumnHjælpere.id = "left-text";
    areaHeaderColumnHjælpere.textContent = "Hjælpere";
    areaHeaderRow.appendChild(areaHeaderColumnHjælpere);
    areaHeader.appendChild(areaHeaderRow);

    await fetch(getFetchPrefix() + '/api/Teams/GetAreaPlan')
    .then(res => { return res.json(); })
    .then(data => data.forEach(data => {
        const areaBodyRow = document.createElement("tr");

        const areaBodyColumnOmråde = document.createElement("td");
        areaBodyColumnOmråde.id = "left-text";
        areaBodyColumnOmråde.textContent = data.område;
        areaBodyColumnOmråde.style = data.område == null ? "border-width: 0px" : areaBodyColumnOmråde.style;
        areaBodyRow.appendChild(areaBodyColumnOmråde);

        const areaBodyColumnVejnavn = document.createElement("td");
        areaBodyColumnVejnavn.id = "left-text";
        areaBodyColumnVejnavn.textContent = data.vejnavn;
        areaBodyColumnVejnavn.style = data.område == null ? "border-width: 0px" : areaBodyColumnVejnavn.style;
        areaBodyRow.appendChild(areaBodyColumnVejnavn);

        const areaBodyColumnProdukt1 = document.createElement("td");
        areaBodyColumnProdukt1.id = "center-text";
        areaBodyColumnProdukt1.textContent = data.produktantal1 > 0 ? data.produktantal1 : null;
        areaBodyRow.appendChild(areaBodyColumnProdukt1);

        areaBodyColumnProdukt1.style = data.produktnavn1.length > 0 ? "display: table-cell; width: 64px; text-align: center" : "display: none";
        areaHeaderColumnProdukt1.style = data.produktnavn1.length > 0 ? "display: table-cell; width: 64px; text-align: center" : "display: none";
        areaHeaderColumnProdukt1.textContent = data.produktnavn1;

        const areaBodyColumnProdukt2 = document.createElement("td");
        areaBodyColumnProdukt2.id = "center-text";
        areaBodyColumnProdukt2.textContent = data.produktantal2 > 0 ? data.produktantal2 : null;
        areaBodyRow.appendChild(areaBodyColumnProdukt2);

        areaBodyColumnProdukt2.style = data.produktnavn2.length > 0 ? "display: table-cell; width: 64px; text-align: center" : "display: none";
        areaHeaderColumnProdukt2.style = data.produktnavn2.length > 0 ? "display: table-cell; width: 64px; text-align: center" : "display: none";
        areaHeaderColumnProdukt2.textContent = data.produktnavn2;

        const areaBodyColumnProdukt3 = document.createElement("td");
        areaBodyColumnProdukt3.id = "center-text";
        areaBodyColumnProdukt3.textContent = data.produktantal3 > 0 ? data.produktantal3 : null;
        areaBodyRow.appendChild(areaBodyColumnProdukt3);

        areaBodyColumnProdukt3.style = data.produktnavn3.length > 0 ? "display: table-cell; width: 64px; text-align: center" : "display: none";
        areaHeaderColumnProdukt3.style = data.produktnavn3.length > 0 ? "display: table-cell; width: 64px; text-align: center" : "display: none";
        areaHeaderColumnProdukt3.textContent = data.produktnavn3;

        const areaBodyColumnProdukt4 = document.createElement("td");
        areaBodyColumnProdukt4.id = "center-text";
        areaBodyColumnProdukt4.textContent = data.produktantal4 > 0 ? data.produktantal4 : null;
        areaBodyRow.appendChild(areaBodyColumnProdukt4);

        areaBodyColumnProdukt4.style = data.produktnavn4.length > 0 ? "display: table-cell; width: 64px; text-align: center" : "display: none";
        areaHeaderColumnProdukt4.style = data.produktnavn4.length > 0 ? "display: table-cell; width: 64px; text-align: center" : "display: none";
        areaHeaderColumnProdukt4.textContent = data.produktnavn4;

        const areaBodyColumnProdukt5 = document.createElement("td");
        areaBodyColumnProdukt5.id = "center-text";
        areaBodyColumnProdukt5.textContent = data.produktantal5 > 0 ? data.produktantal5 : null;
        areaBodyRow.appendChild(areaBodyColumnProdukt5);

        areaBodyColumnProdukt5.style = data.produktnavn5.length > 0 ? "display: table-cell; width: 64px; text-align: center" : "display: none";
        areaHeaderColumnProdukt5.style = data.produktnavn5.length > 0 ? "display: table-cell; width: 64px; text-align: center" : "display: none";
        areaHeaderColumnProdukt5.textContent = data.produktnavn5;

        const areaBodyColumnSamletantal = document.createElement("td");
        areaBodyColumnSamletantal.id = "right-text";
        areaBodyColumnSamletantal.textContent = data.samletantal;
        areaBodyRow.appendChild(areaBodyColumnSamletantal);
        
        const areaBodyColumnSamletvægt = document.createElement("td");
        areaBodyColumnSamletvægt.id = "right-text";
        areaBodyColumnSamletvægt.textContent = data.samletvægt / 1000;
        areaBodyRow.appendChild(areaBodyColumnSamletvægt);

        const areaBodyColumnRute = document.createElement("td");
        areaBodyColumnRute.id = "right-text";
        areaBodyColumnRute.textContent = data.rute;
        areaBodyColumnRute.style = data.område == null ? "border-width: 0px" : areaBodyColumnRute.style;
        areaBodyRow.appendChild(areaBodyColumnRute);

        const areaBodyColumnChauffør = document.createElement("td");
        areaBodyColumnChauffør.id = "left-text";
        areaBodyColumnChauffør.textContent = data.chauffør;
        areaBodyColumnChauffør.style = data.område == null ? "border-width: 0px" : areaBodyColumnChauffør.style;
        areaBodyRow.appendChild(areaBodyColumnChauffør);

        const areaBodyColumnHjælpere = document.createElement("td");
        areaBodyColumnHjælpere.id = "left-text";
        areaBodyColumnHjælpere.textContent = data.hjælpere;
        areaBodyColumnHjælpere.style = data.område == null ? "border-width: 0px" : areaBodyColumnHjælpere.style;
        areaBodyRow.appendChild(areaBodyColumnHjælpere);

        areaBody.appendChild(areaBodyRow);
    }))
    .catch(error => console.log(error));
}

async function displayDrivePlan()
{
    const driveHeader = document.getElementById("drive-header");
    driveHeader.innerHTML = "";
    const driveBody = document.getElementById("drive-body");
    driveBody.innerHTML = "";

    const login = JSON.parse(sessionStorage.getItem("login")) || [];
    if (login.length == 0 || login[0].navn.length == 0)
    {
        return;
    }

    const driveHeaderRow = document.createElement("tr");

    const driveHeaderColumnSide = document.createElement("th");
    driveHeaderColumnSide.id = "left-text";
    driveHeaderColumnSide.textContent = "Side";
    driveHeaderRow.appendChild(driveHeaderColumnSide);
    driveHeader.appendChild(driveHeaderRow);

    const driveHeaderColumnOmråde = document.createElement("th");
    driveHeaderColumnOmråde.id = "left-text";
    driveHeaderColumnOmråde.textContent = "Område";
    driveHeaderRow.appendChild(driveHeaderColumnOmråde);
    driveHeader.appendChild(driveHeaderRow);

    const driveHeaderColumnRute = document.createElement("th");
    driveHeaderColumnRute.id = "left-text";
    driveHeaderColumnRute.textContent = "Rute";
    driveHeaderRow.appendChild(driveHeaderColumnRute);
    driveHeader.appendChild(driveHeaderRow);

    const driveHeaderColumnNavn = document.createElement("th");
    driveHeaderColumnNavn.id = "left-text";
    driveHeaderColumnNavn.textContent = "Navn";
    driveHeaderRow.appendChild(driveHeaderColumnNavn);
    driveHeader.appendChild(driveHeaderRow);

    const driveHeaderColumnVejnavn = document.createElement("th");
    driveHeaderColumnVejnavn.id = "left-text";
    driveHeaderColumnVejnavn.textContent = "Vejnavn";
    driveHeaderRow.appendChild(driveHeaderColumnVejnavn);
    driveHeader.appendChild(driveHeaderRow);

    const driveHeaderColumnHusnr = document.createElement("th");
    driveHeaderColumnHusnr.id = "left-text";
    driveHeaderColumnHusnr.textContent = "Husnr";
    driveHeaderRow.appendChild(driveHeaderColumnHusnr);
    driveHeader.appendChild(driveHeaderRow);

    const driveHeaderColumnProdukt1 = document.createElement("th");
    driveHeaderColumnProdukt1.id = "left-text";
    driveHeaderColumnProdukt1.textContent = "Prod.1";
    driveHeaderRow.appendChild(driveHeaderColumnProdukt1);
    driveHeader.appendChild(driveHeaderRow);

    const driveHeaderColumnProdukt2 = document.createElement("th");
    driveHeaderColumnProdukt2.id = "left-text";
    driveHeaderColumnProdukt2.textContent = "Prod.2";
    driveHeaderRow.appendChild(driveHeaderColumnProdukt2);
    driveHeader.appendChild(driveHeaderRow);

    const driveHeaderColumnProdukt3 = document.createElement("th");
    driveHeaderColumnProdukt3.id = "left-text";
    driveHeaderColumnProdukt3.textContent = "Prod.3";
    driveHeaderRow.appendChild(driveHeaderColumnProdukt3);
    driveHeader.appendChild(driveHeaderRow);

    const driveHeaderColumnProdukt4 = document.createElement("th");
    driveHeaderColumnProdukt4.id = "left-text";
    driveHeaderColumnProdukt4.textContent = "Prod.4";
    driveHeaderRow.appendChild(driveHeaderColumnProdukt4);
    driveHeader.appendChild(driveHeaderRow);

    const driveHeaderColumnProdukt5 = document.createElement("th");
    driveHeaderColumnProdukt5.id = "left-text";
    driveHeaderColumnProdukt5.textContent = "Prod.5";
    driveHeaderRow.appendChild(driveHeaderColumnProdukt5);
    driveHeader.appendChild(driveHeaderRow);

    const driveHeaderColumnSamletantal = document.createElement("th");
    driveHeaderColumnSamletantal.id = "right-text";
    driveHeaderColumnSamletantal.textContent = "Antal";
    driveHeaderRow.appendChild(driveHeaderColumnSamletantal);
    driveHeader.appendChild(driveHeaderRow);

    const driveHeaderColumnSamletvægt = document.createElement("th");
    driveHeaderColumnSamletvægt.id = "right-text";
    driveHeaderColumnSamletvægt.textContent = "Vægt";
    driveHeaderRow.appendChild(driveHeaderColumnSamletvægt);
    driveHeader.appendChild(driveHeaderRow);

    const driveHeaderColumnChauffør = document.createElement("th");
    driveHeaderColumnChauffør.id = "left-text";
    driveHeaderColumnChauffør.textContent = "Chauffør";
    driveHeaderRow.appendChild(driveHeaderColumnChauffør);
    driveHeader.appendChild(driveHeaderRow);

    const driveHeaderColumnHjælpere = document.createElement("th");
    driveHeaderColumnHjælpere.id = "left-text";
    driveHeaderColumnHjælpere.textContent = "Hjælpere";
    driveHeaderRow.appendChild(driveHeaderColumnHjælpere);
    driveHeader.appendChild(driveHeaderRow);

    await fetch(getFetchPrefix() + '/api/Teams/GetDrivePlan')
    .then(res => { return res.json(); })
    .then(data => data.forEach(data => {
        const driveBodyRow = document.createElement("tr");

        const driveBodyColumnSide = document.createElement("td");
        driveBodyColumnSide.id = "left-text";
        driveBodyColumnSide.textContent = data.side;
        driveBodyColumnSide.style = data.område == null ? "border-width: 0px" : driveBodyColumnSide.style;
        driveBodyRow.appendChild(driveBodyColumnSide);

        const driveBodyColumnOmråde = document.createElement("td");
        driveBodyColumnOmråde.id = "left-text";
        driveBodyColumnOmråde.textContent = data.område;
        driveBodyColumnOmråde.style = data.område == null ? "border-width: 0px" : driveBodyColumnOmråde.style;
        driveBodyRow.appendChild(driveBodyColumnOmråde);

        const driveBodyColumnRute = document.createElement("td");
        driveBodyColumnRute.id = "left-text";
        driveBodyColumnRute.textContent = data.rute;
        driveBodyColumnRute.style = data.område == null ? "border-width: 0px" : driveBodyColumnRute.style;
        driveBodyRow.appendChild(driveBodyColumnRute);

        const driveBodyColumnNavn = document.createElement("td");
        driveBodyColumnNavn.id = "left-text";
        driveBodyColumnNavn.textContent = data.navn;
        driveBodyColumnNavn.style = data.område == null ? "border-width: 0px" : driveBodyColumnNavn.style;
        driveBodyRow.appendChild(driveBodyColumnNavn);

        const driveBodyColumnVejnavn = document.createElement("td");
        driveBodyColumnVejnavn.id = "left-text";
        driveBodyColumnVejnavn.textContent = data.vejnavn;
        driveBodyColumnVejnavn.style = data.område == null ? "border-width: 0px" : driveBodyColumnVejnavn.style;
        driveBodyRow.appendChild(driveBodyColumnVejnavn);

        const driveBodyColumnHusnr = document.createElement("td");
        driveBodyColumnHusnr.id = "left-text";
        driveBodyColumnHusnr.textContent = data.husnr;
        driveBodyColumnHusnr.style = data.område == null ? "border-width: 0px" : driveBodyColumnHusnr.style;
        driveBodyRow.appendChild(driveBodyColumnHusnr);

        const driveBodyColumnProdukt1 = document.createElement("td");
        driveBodyColumnProdukt1.id = "center-text";
        driveBodyColumnProdukt1.textContent = data.produktantal1 > 0 ? data.produktantal1 : null;
        driveBodyRow.appendChild(driveBodyColumnProdukt1);

        driveBodyColumnProdukt1.style = data.produktnavn1.length > 0 ? "display: table-cell; width: 64px; text-align: center" : "display: none";
        driveHeaderColumnProdukt1.style = data.produktnavn1.length > 0 ? "display: table-cell; width: 64px; text-align: center" : "display: none";
        driveHeaderColumnProdukt1.textContent = data.produktnavn1;

        const driveBodyColumnProdukt2 = document.createElement("td");
        driveBodyColumnProdukt2.id = "center-text";
        driveBodyColumnProdukt2.textContent = data.produktantal2 > 0 ? data.produktantal2 : null;
        driveBodyRow.appendChild(driveBodyColumnProdukt2);

        driveBodyColumnProdukt2.style = data.produktnavn2.length > 0 ? "display: table-cell; width: 64px; text-align: center" : "display: none";
        driveHeaderColumnProdukt2.style = data.produktnavn2.length > 0 ? "display: table-cell; width: 64px; text-align: center" : "display: none";
        driveHeaderColumnProdukt2.textContent = data.produktnavn2;

        const driveBodyColumnProdukt3 = document.createElement("td");
        driveBodyColumnProdukt3.id = "center-text";
        driveBodyColumnProdukt3.textContent = data.produktantal3 > 0 ? data.produktantal3 : null;
        driveBodyRow.appendChild(driveBodyColumnProdukt3);

        driveBodyColumnProdukt3.style = data.produktnavn3.length > 0 ? "display: table-cell; width: 64px; text-align: center" : "display: none";
        driveHeaderColumnProdukt3.style = data.produktnavn3.length > 0 ? "display: table-cell; width: 64px; text-align: center" : "display: none";
        driveHeaderColumnProdukt3.textContent = data.produktnavn3;

        const driveBodyColumnProdukt4 = document.createElement("td");
        driveBodyColumnProdukt4.id = "center-text";
        driveBodyColumnProdukt4.textContent = data.produktantal4 > 0 ? data.produktantal4 : null;
        driveBodyRow.appendChild(driveBodyColumnProdukt4);

        driveBodyColumnProdukt4.style = data.produktnavn4.length > 0 ? "display: table-cell; width: 64px; text-align: center" : "display: none";
        driveHeaderColumnProdukt4.style = data.produktnavn4.length > 0 ? "display: table-cell; width: 64px; text-align: center" : "display: none";
        driveHeaderColumnProdukt4.textContent = data.produktnavn4;

        const driveBodyColumnProdukt5 = document.createElement("td");
        driveBodyColumnProdukt5.id = "center-text";
        driveBodyColumnProdukt5.textContent = data.produktantal5 > 0 ? data.produktantal5 : null;
        driveBodyRow.appendChild(driveBodyColumnProdukt5);

        driveBodyColumnProdukt5.style = data.produktnavn5.length > 0 ? "display: table-cell; width: 64px; text-align: center" : "display: none";
        driveHeaderColumnProdukt5.style = data.produktnavn5.length > 0 ? "display: table-cell; width: 64px; text-align: center" : "display: none";
        driveHeaderColumnProdukt5.textContent = data.produktnavn5;

        const driveBodyColumnLeveringsantal = document.createElement("td");
        driveBodyColumnLeveringsantal.id = "right-text";
        driveBodyColumnLeveringsantal.textContent = data.leveringsantal;
        driveBodyRow.appendChild(driveBodyColumnLeveringsantal);
        
        const driveBodyColumnLeveringsvægt = document.createElement("td");
        driveBodyColumnLeveringsvægt.id = "right-text";
        driveBodyColumnLeveringsvægt.textContent = data.leveringsvægt / 1000;
        driveBodyRow.appendChild(driveBodyColumnLeveringsvægt);

        const driveBodyColumnChauffør = document.createElement("td");
        driveBodyColumnChauffør.id = "left-text";
        driveBodyColumnChauffør.textContent = data.chauffør;
        driveBodyColumnChauffør.style = data.område == null ? "border-width: 0px" : driveBodyColumnChauffør.style;
        driveBodyRow.appendChild(driveBodyColumnChauffør);

        const driveBodyColumnHjælpere = document.createElement("td");
        driveBodyColumnHjælpere.id = "left-text";
        driveBodyColumnHjælpere.textContent = data.hjælpere;
        driveBodyColumnHjælpere.style = data.område == null ? "border-width: 0px" : driveBodyColumnHjælpere.style;
        driveBodyRow.appendChild(driveBodyColumnHjælpere);

        driveBody.appendChild(driveBodyRow);
    }))
    .catch(error => console.log(error));
}

async function generatePlanPdf()
{
    const response = await fetch(getFetchPrefix() + '/api/Teams/GenerateDrivePdf');

    if (response.ok) {
        const blob = await response.blob();
        const url = window.URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = "Køresedler.pdf";
        document.body.appendChild(a);
        a.click();
        a.remove();
        window.URL.revokeObjectURL(url);
    } else {
        alert("Der opstod en fejl under generering af Køresedler (PDF)");
    }
}
