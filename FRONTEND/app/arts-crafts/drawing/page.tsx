
"use client";

import React, { useEffect, useRef, useState } from "react";
import "./drawing-studio.css";

const colors = [
  "#000000", "#EF4444", "#F97316", "#FACC15",
  "#22C55E", "#14B8A6", "#3B82F6", "#8B5CF6",
  "#EC4899", "#A16207", "#FFFFFF", "#64748B"
];

export default function DrawingStudioPage() {
  const canvasRef = useRef<HTMLCanvasElement>(null);
  const drawingRef = useRef(false);

  const [color, setColor] = useState("#000000");
  const [brushSize, setBrushSize] = useState(5);
  const [tool, setTool] = useState<"brush" | "eraser">("brush");

  useEffect(() => {
    const canvas = canvasRef.current;
    if (!canvas) return;

    const resizeCanvas = () => {
      const rect = canvas.getBoundingClientRect();
      if (!rect.width || !rect.height) return;

      const previous = document.createElement("canvas");
      previous.width = canvas.width;
      previous.height = canvas.height;

      const previousContext = previous.getContext("2d");
      previousContext?.drawImage(canvas, 0, 0);

      const ratio = window.devicePixelRatio || 1;

      canvas.width = rect.width * ratio;
      canvas.height = rect.height * ratio;

      const ctx = canvas.getContext("2d");
      if (!ctx) return;

      ctx.scale(ratio, ratio);
      ctx.fillStyle = "#FFFFFF";
      ctx.fillRect(0, 0, rect.width, rect.height);

      if (previous.width && previous.height) {
        ctx.drawImage(
          previous,
          0, 0, previous.width, previous.height,
          0, 0, rect.width, rect.height
        );
      }
    };

    resizeCanvas();

    const observer = new ResizeObserver(resizeCanvas);
    observer.observe(canvas);

    return () => observer.disconnect();
  }, []);

  const getPosition = (event: React.PointerEvent<HTMLCanvasElement>) => {
    const canvas = canvasRef.current!;
    const rect = canvas.getBoundingClientRect();

    return {
      x: event.clientX - rect.left,
      y: event.clientY - rect.top
    };
  };

  const startDrawing = (event: React.PointerEvent<HTMLCanvasElement>) => {
    const canvas = canvasRef.current;
    const ctx = canvas?.getContext("2d");

    if (!canvas || !ctx) return;

    drawingRef.current = true;
    canvas.setPointerCapture(event.pointerId);

    const { x, y } = getPosition(event);

    ctx.beginPath();
    ctx.moveTo(x, y);
    ctx.lineTo(x + 0.01, y + 0.01);
    ctx.strokeStyle = tool === "eraser" ? "#FFFFFF" : color;
    ctx.lineWidth = brushSize;
    ctx.lineCap = "round";
    ctx.lineJoin = "round";
    ctx.stroke();
  };

  const draw = (event: React.PointerEvent<HTMLCanvasElement>) => {
    if (!drawingRef.current) return;

    const canvas = canvasRef.current;
    const ctx = canvas?.getContext("2d");
    if (!ctx) return;

    const { x, y } = getPosition(event);

    ctx.lineTo(x, y);
    ctx.strokeStyle = tool === "eraser" ? "#FFFFFF" : color;
    ctx.lineWidth = brushSize;
    ctx.lineCap = "round";
    ctx.lineJoin = "round";
    ctx.stroke();
  };

  const stopDrawing = () => {
    drawingRef.current = false;
  };

  const clearCanvas = () => {
    const canvas = canvasRef.current;
    const ctx = canvas?.getContext("2d");

    if (!canvas || !ctx) return;

    ctx.fillStyle = "#FFFFFF";
    ctx.fillRect(0, 0, canvas.width, canvas.height);
  };

  const downloadArtwork = () => {
    const canvas = canvasRef.current;
    if (!canvas) return;

    const link = document.createElement("a");
    link.download = `my-artwork-${Date.now()}.png`;
    link.href = canvas.toDataURL("image/png");
    link.click();
  };

  return (
    <main className="art-drawing-page">
      <header className="art-drawing-header">
        <div>
          <span className="art-drawing-label">MY CREATIVE SPACE</span>
          <h1>Drawing Studio 🎨</h1>
          <p>Imagine something beautiful and bring it to life!</p>
        </div>
      </header>

      <section className="art-drawing-workspace">
        <div className="art-drawing-toolbar">

          <div className="art-tool-group">
            <span className="art-tool-title">Drawing Tools</span>

            <button
              className={tool === "brush" ? "art-tool-active" : ""}
              onClick={() => setTool("brush")}
              type="button"
            >
              <span>✏️</span> Pencil
            </button>

            <button
              className={tool === "eraser" ? "art-tool-active" : ""}
              onClick={() => setTool("eraser")}
              type="button"
            >
              <span>🧽</span> Eraser
            </button>
          </div>

          <div className="art-tool-group">
            <span className="art-tool-title">Choose Colour</span>

            <div className="art-color-palette">
              {colors.map((item) => (
                <button
                  key={item}
                  type="button"
                  aria-label={`Choose ${item}`}
                  title={item}
                  className={`art-color-option ${
                    color === item ? "art-color-selected" : ""
                  }`}
                  style={{ backgroundColor: item }}
                  onClick={() => {
                    setColor(item);
                    setTool("brush");
                  }}
                />
              ))}
            </div>
          </div>

          <div className="art-tool-group art-brush-group">
            <label htmlFor="art-brush-size">
              Brush Size: {brushSize}px
            </label>

            <input
              id="art-brush-size"
              type="range"
              min="1"
              max="30"
              value={brushSize}
              onChange={(event) =>
                setBrushSize(Number(event.target.value))
              }
            />
          </div>

          <div className="art-action-buttons">
            <button
              type="button"
              className="art-clear-button"
              onClick={clearCanvas}
            >
              Clear Canvas
            </button>

            <button
              type="button"
              className="art-save-button"
              onClick={downloadArtwork}
            >
              ⬇ Download Artwork
            </button>
          </div>
        </div>

        <div className="art-canvas-container">
          <div className="art-canvas-heading">
            <strong>My Drawing Paper</strong>
            <span>Let your imagination fly!</span>
          </div>

          <canvas
            ref={canvasRef}
            className="art-drawing-canvas"
            onPointerDown={startDrawing}
            onPointerMove={draw}
            onPointerUp={stopDrawing}
            onPointerCancel={stopDrawing}
            onLostPointerCapture={stopDrawing}
          />
        </div>
      </section>

      <footer className="art-drawing-footer">
        🌈 Every masterpiece starts with imagination!
      </footer>
    </main>
  );
}
