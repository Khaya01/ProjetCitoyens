// Small wrapper around Leaflet, called from Blazor through JS interop.
window.carteLeaflet = (function () {
    const cartes = {}; // one entry per map on the page: { map, marker }

    function afficher(id, lat, lon, libelle) {
        const el = document.getElementById(id);
        if (!el) return;

        let c = cartes[id];
        // If Blazor re-created the <div>, the old map is stale: rebuild it.
        if (c && c.map.getContainer() !== el) { c.map.remove(); c = null; }

        if (!c) {
            const map = L.map(el).setView([lat, lon], 16);
            L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
                maxZoom: 19,
                attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>'
            }).addTo(map);
            c = { map: map, marker: L.marker([lat, lon]).addTo(map) };
            cartes[id] = c;
        } else {
            c.map.setView([lat, lon], 16);
            c.marker.setLatLng([lat, lon]);
        }

        // textContent (not innerHTML) so an address can never inject HTML (XSS).
        if (libelle) {
            const p = document.createElement('div');
            p.textContent = libelle;
            c.marker.bindPopup(p);
        }
        setTimeout(() => c.map.invalidateSize(), 100); // fixes grey tiles if the container just appeared
    }

    function detruire(id) {
        const c = cartes[id];
        if (c) { c.map.remove(); delete cartes[id]; }
    }

    return { afficher: afficher, detruire: detruire };
})();