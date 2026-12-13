window.tourMap = {
    maps: {},
    markers: {},
    latlngs: {},
    passed: {},

    init: function (elementId, points) {
        this.dispose(elementId);

        const map = L.map(elementId);
        this.maps[elementId] = map;

        L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
            maxZoom: 19,
            attribution: '&copy; участники OpenStreetMap'
        }).addTo(map);

        const latlngs = [];
        const markers = [];
        points.forEach(function (p, i) {
            const ll = [p.lat, p.lng];
            latlngs.push(ll);

            const popup = document.createElement('div');
            popup.textContent = (i + 1) + '. ' + p.name;
            markers.push(L.marker(ll).addTo(map).bindPopup(popup, { autoPan: false }));
        });

        this.markers[elementId] = markers;
        this.latlngs[elementId] = latlngs;

        if (latlngs.length > 1) {
            const line = L.polyline(latlngs, { color: '#0d6efd', weight: 4 }).addTo(map);
            map.fitBounds(line.getBounds(), { padding: [30, 30] });
        } else if (latlngs.length === 1) {
            map.setView(latlngs[0], 14);
        } else {
            map.setView([55.75, 37.62], 10);
        }
    },

    focusStop: function (elementId, index) {
        const map = this.maps[elementId];
        const latlngs = this.latlngs[elementId];
        const markers = this.markers[elementId];
        if (!map || !latlngs || index < 0 || index >= latlngs.length) return;

        if (this.passed[elementId]) {
            map.removeLayer(this.passed[elementId]);
        }
        this.passed[elementId] = L.polyline(latlngs.slice(0, index + 1), {
            color: '#198754',
            weight: 6
        }).addTo(map);

        map.flyTo(latlngs[index], 15, { duration: 1 });
        markers[index].openPopup();
    },

    dispose: function (elementId) {
        const map = this.maps[elementId];
        if (map) {
            map.remove();
        }
        delete this.maps[elementId];
        delete this.markers[elementId];
        delete this.latlngs[elementId];
        delete this.passed[elementId];
    }
    
};
window.scrollToElement = function (id) {
    const el = document.getElementById(id);
    if (el) {
        el.scrollIntoView({ behavior: 'smooth', block: 'start' });
    }
};