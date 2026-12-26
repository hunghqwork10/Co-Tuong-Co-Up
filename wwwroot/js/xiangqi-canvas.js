const xiangqiCanvas = {
    init(canvas, width, height, dotNetHelper) {
        canvas.width = width;
        canvas.height = height;
        canvas.dotNetHelper = dotNetHelper;

        canvas.addEventListener('click', (e) => {
            const rect = canvas.getBoundingClientRect();
            const offsetX = e.clientX - rect.left;
            const offsetY = e.clientY - rect.top;
            if (canvas.dotNetHelper) {
                canvas.dotNetHelper.invokeMethodAsync('HandleCanvasClick', offsetX, offsetY);
            }
        });
    },

    draw(canvas, pieces, selectedPieceId, cellSize, margin, pieceRadius, pieceFontSize, boardWidth, boardHeight) {
        const ctx = canvas.getContext('2d');
        ctx.clearRect(0, 0, boardWidth, boardHeight);

        ctx.strokeStyle = '#333';

        // Border
        ctx.lineWidth = 2;
        ctx.strokeRect(margin, margin, cellSize * 8, cellSize * 9);

        // Horizontal lines
        for (let r = 0; r < 10; r++) {
            const y = margin + r * cellSize;
            ctx.beginPath();
            ctx.moveTo(margin, y);
            ctx.lineTo(margin + cellSize * 8, y);
            ctx.lineWidth = (r === 4 || r === 5) ? 1 : 1.5;
            ctx.stroke();
        }

        // Vertical lines
        for (let f = 0; f < 9; f++) {
            const x = margin + f * cellSize;
            ctx.beginPath();
            ctx.moveTo(x, margin);
            ctx.lineTo(x, margin + cellSize * 9);
            ctx.lineWidth = 1.5;
            ctx.stroke();
        }

        // Palaces
        ctx.lineWidth = 1.5;
        // Black palace (top)
        ctx.beginPath();
        ctx.moveTo(margin + 3 * cellSize, margin);
        ctx.lineTo(margin + 5 * cellSize, margin + 2 * cellSize);
        ctx.stroke();
        ctx.beginPath();
        ctx.moveTo(margin + 5 * cellSize, margin);
        ctx.lineTo(margin + 3 * cellSize, margin + 2 * cellSize);
        ctx.stroke();

        // Red palace (bottom)
        ctx.beginPath();
        ctx.moveTo(margin + 3 * cellSize, margin + 7 * cellSize);
        ctx.lineTo(margin + 5 * cellSize, margin + 9 * cellSize);
        ctx.stroke();
        ctx.beginPath();
        ctx.moveTo(margin + 5 * cellSize, margin + 7 * cellSize);
        ctx.lineTo(margin + 3 * cellSize, margin + 9 * cellSize);
        ctx.stroke();

        // River text
        ctx.font = 'bold 16px sans-serif';
        ctx.fillStyle = '#555';
        ctx.textAlign = 'center';
        ctx.fillText('Chu River', boardWidth / 2, margin + 4 * cellSize + cellSize / 2 - 4);
        ctx.fillText('Han Border', boardWidth / 2, margin + 5 * cellSize + cellSize / 2 + 10);

        // Pieces
        for (const piece of pieces) {
            const x = margin + piece.file * cellSize;
            const y = margin + piece.rank * cellSize;
            const isSelected = piece.id === selectedPieceId;

            ctx.beginPath();
            ctx.arc(x, y, pieceRadius, 0, Math.PI * 2);
            ctx.fillStyle = isSelected ? '#ffe066' : '#fff';
            ctx.fill();
            ctx.strokeStyle = '#333';
            ctx.lineWidth = 1.5;
            ctx.stroke();

            ctx.fillStyle = piece.side === 0 ? '#c00' : '#000';
            ctx.font = `bold ${pieceFontSize}px sans-serif`;
            ctx.textAlign = 'center';
            ctx.textBaseline = 'middle';
            ctx.fillText(piece.name, x, y + 4);

            if (isSelected) {
                ctx.beginPath();
                ctx.arc(x, y, 14, 0, Math.PI * 2);
                ctx.strokeStyle = '#ff9800';
                ctx.lineWidth = 2;
                ctx.setLineDash([6, 4]);
                ctx.stroke();
                ctx.setLineDash([]);
            }
        }
    }
};

export default xiangqiCanvas;
