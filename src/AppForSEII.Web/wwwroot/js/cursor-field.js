(() => {
    if (window.__agCursorFieldInitialized) return;
    window.__agCursorFieldInitialized = true;

    const reduceMotion = window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    if (reduceMotion) return;

    // Studio CAD palette: blueprint blue, cyan, graphite slate, subtle amber accent
    const palette = [
        '#0071E3',
        '#0284C7',
        '#64748B',
        '#2563EB',
        '#0EA5E9',
        '#F59E0B'
    ];

    function ensureCanvas() {
        let canvas = document.getElementById('ag-cursor-canvas');
        if (!canvas) {
            canvas = document.createElement('canvas');
            canvas.id = 'ag-cursor-canvas';
            canvas.className = 'ag-cursor-canvas';
            canvas.setAttribute('aria-hidden', 'true');
            document.body.appendChild(canvas);
        }
        return canvas;
    }

    const canvas = ensureCanvas();
    const ctx = canvas.getContext('2d');
    if (!ctx) return;

    let width = window.innerWidth;
    let height = window.innerHeight;
    let dpr = Math.min(window.devicePixelRatio || 1, 2);

    function resize() {
        width = window.innerWidth;
        height = window.innerHeight;
        dpr = Math.min(window.devicePixelRatio || 1, 2);
        canvas.width = Math.floor(width * dpr);
        canvas.height = Math.floor(height * dpr);
        canvas.style.width = `${width}px`;
        canvas.style.height = `${height}px`;
        ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
    }

    resize();
    window.addEventListener('resize', resize, { passive: true });

    const pointer = {
        x: width * 0.56,
        y: height * 0.38,
        tx: width * 0.56,
        ty: height * 0.38,
        rawX: -9999,
        rawY: -9999,
        active: false
    };

    const lens = {
        x: 0,
        y: 0,
        r: 0,
        targetR: 0
    };

    // Concentric dashed CAD orbital guide rings around the cursor
    const orbitRings = [
        { radius: 210, dash: [14, 10], speed: 0.0020, alpha: 0.14, color: '#0071E3', offset: 0.0 },
        { radius: 350, dash: [24, 16, 4, 16], speed: -0.0014, alpha: 0.11, color: '#0284C7', offset: 1.2 },
        { radius: 500, dash: [18, 14], speed: 0.0010, alpha: 0.09, color: '#64748B', offset: 2.5 }
    ];

    const nodeCount = 145;
    const nodes = [];

    for (let i = 0; i < nodeCount; i++) {
        const ring = i / nodeCount;
        const baseAngle = i * 2.399963229728653;
        const baseRadius = 160 + Math.pow(ring, 0.8) * 485 + (Math.random() - 0.5) * 48;
        const dir = i % 2 === 0 ? 1 : -1;

        // 0 = tangential orbital line, 1 = CAD crosshair (+), 2 = isometric 3D cube
        const kindRoll = Math.random();
        const kind = kindRoll < 0.50 ? 0 : (kindRoll < 0.76 ? 1 : 2);
        const colorIndex = Math.random() < 0.12 ? 5 : (i % 5);

        nodes.push({
            kind,
            dir,
            angle: baseAngle,
            radius: baseRadius,
            orbitSpeed: (0.0012 + Math.random() * 0.0016) * dir,
            spin: Math.random() * Math.PI * 2,
            spinSpeed: (0.008 + Math.random() * 0.012) * dir,
            size: kind === 2 ? (5.5 + Math.random() * 3.5) : (kind === 1 ? (4.0 + Math.random() * 2.5) : (8.0 + Math.random() * 8.0)),
            thickness: kind === 2 ? 1.4 : 1.55,
            color: palette[colorIndex],
            alpha: 0.48 + Math.random() * 0.34,
            x: pointer.x + Math.cos(baseAngle) * baseRadius,
            y: pointer.y + Math.sin(baseAngle) * baseRadius,
            followLag: 0.04 + (1 - ring) * 0.05
        });
    }

    window.addEventListener('pointermove', (e) => {
        pointer.tx = e.clientX;
        pointer.ty = e.clientY;
        pointer.rawX = e.clientX;
        pointer.rawY = e.clientY;
        pointer.active = true;
    }, { passive: true });

    window.addEventListener('pointerleave', () => {
        pointer.active = false;
        pointer.rawX = -9999;
        pointer.rawY = -9999;
    }, { passive: true });

    function drawIsoHexCube(x, y, s, rot) {
        ctx.save();
        ctx.translate(x, y);
        ctx.rotate(rot);
        ctx.beginPath();
        for (let k = 0; k < 6; k++) {
            const a = (Math.PI / 3) * k - Math.PI / 6;
            const px = Math.cos(a) * s;
            const py = Math.sin(a) * s;
            if (k === 0) ctx.moveTo(px, py);
            else ctx.lineTo(px, py);
        }
        ctx.closePath();
        for (let k = 0; k < 3; k++) {
            const a = (Math.PI * 2 / 3) * k + Math.PI / 6;
            ctx.moveTo(0, 0);
            ctx.lineTo(Math.cos(a) * s, Math.sin(a) * s);
        }
        ctx.stroke();
        ctx.restore();
    }

    function drawCrosshair(x, y, s, rot) {
        const c = Math.cos(rot) * s;
        const sn = Math.sin(rot) * s;
        ctx.beginPath();
        ctx.moveTo(x - c, y - sn);
        ctx.lineTo(x + c, y + sn);
        ctx.moveTo(x + sn, y - c);
        ctx.lineTo(x - sn, y + c);
        ctx.stroke();
    }

    function updateEclipseLens() {
        const scope = document.querySelector('.ds-eclipse-scope');
        if (!scope) return;

        // Trigger strictly bounded to the headline (h1) with the exact 42px margin
        const triggerEl = scope.querySelector('.ds-eclipse-base .ap-hero-title') || scope;
        const triggerRect = triggerEl.getBoundingClientRect();
        const scopeRect = scope.getBoundingClientRect();

        const pad = 42;
        const inside =
            pointer.active &&
            pointer.rawX >= triggerRect.left - pad &&
            pointer.rawX <= triggerRect.right + pad &&
            pointer.rawY >= triggerRect.top - pad &&
            pointer.rawY <= triggerRect.bottom + pad;

        const targetX = pointer.rawX - scopeRect.left;
        const targetY = pointer.rawY - scopeRect.top;

        if (inside) {
            if (lens.r < 1) {
                lens.x = targetX;
                lens.y = targetY;
            } else {
                lens.x += (targetX - lens.x) * 0.22;
                lens.y += (targetY - lens.y) * 0.22;
            }
            lens.targetR = 54;
        } else {
            lens.targetR = 0;
        }

        lens.r += (lens.targetR - lens.r) * 0.16;
        if (lens.r < 0.25) lens.r = 0;

        scope.style.setProperty('--lx', `${lens.x.toFixed(1)}px`);
        scope.style.setProperty('--ly', `${lens.y.toFixed(1)}px`);
        scope.style.setProperty('--lr', `${lens.r.toFixed(1)}px`);

        const ring = scope.querySelector('.ds-eclipse-ring');
        if (ring) {
            ring.style.opacity = lens.r > 0.5 ? '1' : '0';
        }
    }

    let t = 0;

    function tick() {
        t += 0.016;

        if (!document.body.contains(canvas)) {
            document.body.appendChild(canvas);
        }

        // Only draw orbital field on Home; keep operational pages 100% clean & zero overhead for Selenium
        const heroStage = document.querySelector('.ds-hero-stage');
        const isHomeVisible = !!(heroStage && heroStage.offsetParent !== null);
        if (!isHomeVisible) {
            ctx.clearRect(0, 0, width, height);
            window.requestAnimationFrame(tick);
            return;
        }

        updateEclipseLens();

        if (!pointer.active) {
            pointer.tx = width * 0.56 + Math.cos(t * 0.35) * 32;
            pointer.ty = height * 0.38 + Math.sin(t * 0.42) * 20;
        }

        pointer.x += (pointer.tx - pointer.x) * 0.08;
        pointer.y += (pointer.ty - pointer.y) * 0.08;

        ctx.clearRect(0, 0, width, height);
        ctx.lineCap = 'round';
        ctx.lineJoin = 'round';

        // 1. Concentric dashed CAD orbital guide rings
        ctx.save();
        ctx.lineWidth = 1.1;
        for (let i = 0; i < orbitRings.length; i++) {
            const rg = orbitRings[i];
            rg.offset += rg.speed;
            ctx.save();
            ctx.translate(pointer.x, pointer.y);
            ctx.rotate(rg.offset);
            ctx.strokeStyle = rg.color;
            ctx.globalAlpha = rg.alpha;
            ctx.setLineDash(rg.dash);
            ctx.beginPath();
            ctx.arc(0, 0, rg.radius, 0, Math.PI * 2);
            ctx.stroke();
            ctx.restore();
        }
        ctx.setLineDash([]);
        ctx.restore();

        // 2. Tangential orbital nodes (cubes, crosshairs, directional lines)
        for (let i = 0; i < nodes.length; i++) {
            const p = nodes[i];
            p.angle += p.orbitSpeed;
            p.spin += p.spinSpeed;
            p.x += (pointer.x + Math.cos(p.angle) * p.radius - p.x) * p.followLag;
            p.y += (pointer.y + Math.sin(p.angle) * p.radius - p.y) * p.followLag;

            ctx.strokeStyle = p.color;
            ctx.lineWidth = p.thickness;
            ctx.globalAlpha = p.alpha;

            if (p.kind === 2) {
                drawIsoHexCube(p.x, p.y, p.size, p.spin);
            } else if (p.kind === 1) {
                drawCrosshair(p.x, p.y, p.size, p.spin * 0.5);
            } else {
                const a = p.angle + (Math.PI * 0.5 * p.dir);
                const half = p.size * 0.5;
                ctx.beginPath();
                ctx.moveTo(p.x - Math.cos(a) * half, p.y - Math.sin(a) * half);
                ctx.lineTo(p.x + Math.cos(a) * half, p.y + Math.sin(a) * half);
                ctx.stroke();
            }
        }

        ctx.globalAlpha = 1;
        window.requestAnimationFrame(tick);
    }

    window.requestAnimationFrame(tick);
})();
