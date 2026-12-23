// Aperçu d'une photo avant l'envoi du formulaire.
// Fonctionne pour tout <input type="file" data-apercu="idDeLImage">
document.addEventListener('change', function (evenement) {
    const champ = evenement.target;
    if (!champ.matches('input[type="file"][data-apercu]')) return;

    const image = document.getElementById(champ.dataset.apercu);
    const fichier = champ.files[0];

    if (image && fichier) {
        image.src = URL.createObjectURL(fichier);
    }
});
// =========================================================
// Recherche instantanée : appelle l'API /api/produits
// pendant que l'utilisateur tape.
// =========================================================
document.querySelectorAll('[data-recherche-instantanee]').forEach(function (formulaire) {
    const champ = formulaire.querySelector('input[name="Recherche"]');
    const boite = formulaire.querySelector('.resultats-recherche');
    let minuterie = null;          // pour attendre la fin de la frappe
    let requeteEnCours = null;     // pour annuler une requête devenue inutile

    // 1. À chaque frappe, on attend 250 ms avant d'appeler l'API
    champ.addEventListener('input', function () {
        clearTimeout(minuterie);
        const texte = champ.value.trim();

        if (texte.length < 2) {
            fermer();
            return;
        }

        minuterie = setTimeout(() => chercher(texte), 250);
    });

    // 2. L'appel à l'API
    async function chercher(texte) {
        // On annule la requête précédente si elle n'est pas finie
        if (requeteEnCours) requeteEnCours.abort();
        requeteEnCours = new AbortController();

        try {
            const adresse = `/api/produits?Recherche=${encodeURIComponent(texte)}&parPage=5`;
            const reponse = await fetch(adresse, { signal: requeteEnCours.signal });

            if (!reponse.ok) {
                afficherMessage('La recherche est indisponible pour le moment.');
                return;
            }

            const page = await reponse.json();
            afficherResultats(page, texte);
        } catch (erreur) {
            if (erreur.name !== 'AbortError') {
                afficherMessage('La recherche est indisponible pour le moment.');
            }
        }
    }

    // 3. Fabriquer la liste des résultats
    function afficherResultats(page, texte) {
        boite.replaceChildren();   // on vide la boîte

        if (page.elements.length === 0) {
            afficherMessage(`Aucun produit pour « ${texte} ».`);
            return;
        }

        page.elements.forEach(function (produit) {
            const lien = document.createElement('a');
            lien.className = 'resultat-item';
            lien.href = `/Catalogue/Details/${produit.id}`;

            const image = document.createElement('img');
            image.src = produit.imageUrl || '/images/produit-defaut.svg';
            image.alt = '';

            const infos = document.createElement('div');

            const nom = document.createElement('div');
            nom.className = 'resultat-nom';
            surligner(nom, produit.nom, texte);

            const details = document.createElement('div');
            details.className = 'resultat-details';
            details.textContent = `${produit.categorieNom} · ${produit.prix.toFixed(2)} DT`
                + (produit.enStock ? '' : ' · Épuisé');

            infos.append(nom, details);
            lien.append(image, infos);
            boite.append(lien);
        });

        // Lien vers tous les résultats dans le catalogue
        const tout = document.createElement('a');
        tout.className = 'resultat-tout';
        tout.href = `/Catalogue?Recherche=${encodeURIComponent(texte)}`;
        tout.textContent = page.total > page.elements.length
            ? `Voir les ${page.total} résultats →`
            : 'Voir dans le catalogue →';
        boite.append(tout);

        boite.hidden = false;
    }

    // 4. Mettre en gras le morceau tapé (« pu » dans « Pull »)
    function surligner(element, texteComplet, recherche) {
        const position = texteComplet.toLowerCase().indexOf(recherche.toLowerCase());
        if (position === -1) {
            element.textContent = texteComplet;
            return;
        }

        const marque = document.createElement('mark');
        marque.textContent = texteComplet.slice(position, position + recherche.length);

        element.append(
            texteComplet.slice(0, position),
            marque,
            texteComplet.slice(position + recherche.length)
        );
    }

    function afficherMessage(message) {
        boite.replaceChildren();
        const p = document.createElement('p');
        p.className = 'resultat-vide';
        p.textContent = message;
        boite.append(p);
        boite.hidden = false;
    }

    function fermer() {
        boite.hidden = true;
        boite.replaceChildren();
    }

    // 5. Fermer la liste : touche Échap, ou clic ailleurs
    champ.addEventListener('keydown', function (e) {
        if (e.key === 'Escape') fermer();
    });

    document.addEventListener('click', function (e) {
        if (!formulaire.contains(e.target)) fermer();
    });
});