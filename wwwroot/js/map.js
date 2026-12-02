window.tourMap = {
    maps: {},

    init: function (elementId, points) {
        this.dispose(elementId);

        const map = L.map(elementId);
        this.maps[elementId] = map;

        L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
            maxZoom: 19,
            attribution: '&copy; участники OpenStreetMap'
        }).addTo(map);

        const latlngs = [];
        points.forEach(function (p, i) {
            const ll = [p.lat, p.lng];
            latlngs.push(ll);

            const popup = document.createElement('div');
            popup.textContent = (i + 1) + '. ' + p.name;
            L.marker(ll).addTo(map).bindPopup(popup);
        });

        if (latlngs.length > 1) {
            const line = L.polyline(latlngs, { color: '#0d6efd', weight: 4 }).addTo(map);
            map.fitBounds(line.getBounds(), { padding: [30, 30] });
        } else if (latlngs.length === 1) {
            map.setView(latlngs[0], 14);
        } else {
            map.setView([55.75, 37.62], 10);
        }
    },

    dispose: function (elementId) {
        const map = this.maps[elementId];
        if (map) {
            map.remove();
            delete this.maps[elementId];
        }
    }
};