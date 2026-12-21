
"use client";

import React, { useCallback, useEffect, useRef, useState } from "react";
import "./drawing-studio.css";
import Navbar from "@/app/components/Navbar";
import Link from "next/link";
import { ArrowLeft } from "lucide-react";

type Tool = "brush" | "eraser" | "line" | "rectangle" | "circle";

const colors = [
  "#000000", "#EF4444", "#F97316", "#FACC15",
  "#22C55E", "#14B8A6", "#3B82F6", "#8B5CF6",
  "#EC4899", "#A16207", "#FFFFFF", "#64748B"
];

const papers = [
  { name: "White", value: "#FFFFFF" },
  { name: "Cream", value: "#FFF7E8" },
  { name: "Pink", value: "#FFF0F5" },
  { name: "Blue", value: "#EFF6FF" },
  { name: "Yellow", value: "#FEFCE8" },
  { name: "Green", value: "#F0FDF4" },
];

const tools: {
  id: Tool;
  icon: string;
  label: string;
}[] = [
  { id: "brush", icon: "✏️", label: "Pencil" },
  { id: "eraser", icon: "🧽", label: "Eraser" },
  { id: "line", icon: "📏", label: "Line" },
  { id: "rectangle", icon: "▭", label: "Rectangle" },
  { id: "circle", icon: "⭕", label: "Circle" },
];
<Navbar/>
export default function DrawingStudioPage() {
  const canvasRef = useRef<HTMLCanvasElement>(null);
  const drawingRef = useRef(false);
  const startPointRef = useRef({ x: 0, y: 0 });
  const historyRef = useRef<ImageData[]>([]);
  const historyIndexRef = useRef(0);
  const startImageRef = useRef<ImageData | null>(null);

  const [color, setColor] = useState("#000000");
  const [brushSize, setBrushSize] = useState(5);
  const [tool, setTool] = useState<Tool>("brush");
  const [paper, setPaper] = useState("#FFFFFF");
  const [historyVersion, setHistoryVersion] = useState(0);
  const [showClearConfirm, setShowClearConfirm] = useState(false);

  const canUndo = historyIndexRef.current > 0;
  const canRedo =
    historyIndexRef.current < historyRef.current.length - 1;

  const saveHistory = useCallback(() => {
    const canvas = canvasRef.current;
    const ctx = canvas?.getContext("2d");

    if (!canvas || !ctx) return;

    const image = ctx.getImageData(
      0, 0, canvas.width, canvas.height
    );

    historyRef.current = historyRef.current.slice(
      0, historyIndexRef.current + 1
    );

    historyRef.current.push(image);

    if (historyRef.current.length > 30) {
      historyRef.current.shift();
    }

    historyIndexRef.current = historyRef.current.length - 1;
    setHistoryVersion((v) => v + 1);
  }, []);

  const restoreHistory = useCallback((index: number) => {
    const canvas = canvasRef.current;
    const ctx = canvas?.getContext("2d");
    const image = historyRef.current[index];

    if (!canvas || !ctx || !image) return;

    ctx.putImageData(image, 0, 0);
    historyIndexRef.current = index;
    setHistoryVersion((v) => v + 1);
  }, []);

  const undo = () => {
    if (historyIndexRef.current > 0) {
      restoreHistory(historyIndexRef.current - 1);
    }
  };

  const redo = () => {
    if (historyIndexRef.current < historyRef.current.length - 1) {
      restoreHistory(historyIndexRef.current + 1);
    }
  };

  useEffect(() => {
    const canvas = canvasRef.current;
    if (!canvas) return;

    const resizeCanvas = () => {
      const rect = canvas.getBoundingClientRect();
      if (!rect.width || !rect.height) return;

      const previous = document.createElement("canvas");
      previous.width = canvas.width;
      previous.height = canvas.height;

      if (previous.width && previous.height) {
        previous.getContext("2d")?.drawImage(canvas, 0, 0);
      }

      const ratio = window.devicePixelRatio || 1;

      canvas.width = Math.round(rect.width * ratio);
      canvas.height = Math.round(rect.height * ratio);

      const ctx = canvas.getContext("2d");
      if (!ctx) return;

      ctx.setTransform(ratio, 0, 0, ratio, 0, 0);

      if (previous.width && previous.height) {
        ctx.drawImage(
          previous,
          0, 0, previous.width, previous.height,
          0, 0, rect.width, rect.height
        );
      }

      historyRef.current = [
        ctx.getImageData(0, 0, canvas.width, canvas.height)
      ];
      historyIndexRef.current = 0;
      setHistoryVersion((v) => v + 1);
    };

    resizeCanvas();

    const observer = new ResizeObserver(resizeCanvas);
    observer.observe(canvas);

    return () => observer.disconnect();
  }, []);

  const getPosition = (
    event: React.PointerEvent<HTMLCanvasElement>
  ) => {
    const rect = event.currentTarget.getBoundingClientRect();

    return {
      x: event.clientX - rect.left,
      y: event.clientY - rect.top,
    };
  };

  const configureBrush = (ctx: CanvasRenderingContext2D) => {
    ctx.strokeStyle = color;
    ctx.lineWidth = brushSize;
    ctx.lineCap = "round";
    ctx.lineJoin = "round";
  };

  const drawShape = (
    ctx: CanvasRenderingContext2D,
    start: { x: number; y: number },
    end: { x: number; y: number }
  ) => {
    ctx.beginPath();

    if (tool === "line") {
      ctx.moveTo(start.x, start.y);
      ctx.lineTo(end.x, end.y);
      ctx.stroke();
    }

    if (tool === "rectangle") {
      ctx.strokeRect(
        start.x,
        start.y,
        end.x - start.x,
        end.y - start.y
      );
    }

    if (tool === "circle") {
      const radius = Math.sqrt(
        Math.pow(end.x - start.x, 2) +
        Math.pow(end.y - start.y, 2)
      );

      ctx.arc(start.x, start.y, radius, 0, Math.PI * 2);
      ctx.stroke();
    }
  };

  const startDrawing = (
    event: React.PointerEvent<HTMLCanvasElement>
  ) => {
    const canvas = canvasRef.current;
    const ctx = canvas?.getContext("2d");

    if (!canvas || !ctx || event.button !== 0) return;

    event.preventDefault();
    drawingRef.current = true;
    canvas.setPointerCapture(event.pointerId);

    const position = getPosition(event);

    startPointRef.current = position;

    startImageRef.current = ctx.getImageData(
      0, 0, canvas.width, canvas.height
    );

    if (tool === "brush") {
      ctx.beginPath();
      configureBrush(ctx);
      ctx.moveTo(position.x, position.y);
      ctx.lineTo(position.x + 0.1, position.y + 0.1);
      ctx.stroke();
    }

    if (tool === "eraser") {
      ctx.beginPath();
      ctx.lineWidth = brushSize * 2;
      ctx.lineCap = "round";
      ctx.lineJoin = "round";
      ctx.globalCompositeOperation = "destination-out";
      ctx.moveTo(position.x, position.y);
      ctx.lineTo(position.x + 0.1, position.y + 0.1);
      ctx.stroke();
      ctx.globalCompositeOperation = "source-over";
    }
  };

  const draw = (
    event: React.PointerEvent<HTMLCanvasElement>
  ) => {
    if (!drawingRef.current) return;

    const canvas = canvasRef.current;
    const ctx = canvas?.getContext("2d");

    if (!canvas || !ctx) return;

    const position = getPosition(event);

    if (tool === "brush") {
      configureBrush(ctx);
      ctx.lineTo(position.x, position.y);
      ctx.stroke();
    }

    if (tool === "eraser") {
      ctx.beginPath();
      ctx.lineWidth = brushSize * 2;
      ctx.lineCap = "round";
      ctx.lineJoin = "round";
      ctx.globalCompositeOperation = "destination-out";
      ctx.lineTo(position.x, position.y);
      ctx.stroke();
      ctx.globalCompositeOperation = "source-over";
    }

    if (
      tool === "line" ||
      tool === "rectangle" ||
      tool === "circle"
    ) {
      if (!startImageRef.current) return;

      ctx.putImageData(startImageRef.current, 0, 0);
      configureBrush(ctx);
      drawShape(ctx, startPointRef.current, position);
    }
  };

  const stopDrawing = (
    event?: React.PointerEvent<HTMLCanvasElement>
  ) => {
    if (!drawingRef.current) return;

    drawingRef.current = false;

    const canvas = canvasRef.current;
    const ctx = canvas?.getContext("2d");

    if (event && canvas?.hasPointerCapture(event.pointerId)) {
      canvas.releasePointerCapture(event.pointerId);
    }

    if (ctx) {
      ctx.beginPath();
      ctx.globalCompositeOperation = "source-over";
    }

    startImageRef.current = null;
    saveHistory();
  };

  const clearCanvas = () => {
    const canvas = canvasRef.current;
    const ctx = canvas?.getContext("2d");

    if (!canvas || !ctx) return;

    ctx.clearRect(0, 0, canvas.width, canvas.height);
    saveHistory();
    setShowClearConfirm(false);
  };

  const changePaper = (newPaper: string) => {
    setPaper(newPaper);
  };

  const downloadArtwork = () => {
    const canvas = canvasRef.current;
    if (!canvas) return;

    const output = document.createElement("canvas");
    output.width = canvas.width;
    output.height = canvas.height;

    const ctx = output.getContext("2d");
    if (!ctx) return;

    ctx.fillStyle = paper;
    ctx.fillRect(0, 0, output.width, output.height);
    ctx.drawImage(canvas, 0, 0);

    const link = document.createElement("a");
    link.download = `my-artwork-${Date.now()}.png`;
    link.href = output.toDataURL("image/png");
    link.click();
  };

  return (
    <main className="art-drawing-page">
 <Link href="/" className="art-drawing-page-back-home">
      <ArrowLeft size={18} />
      Back to Home
    </Link>
      <header className="art-drawing-header">
        <div className="art-header-content">
          <div>
          
            <h1>Drawing Studio 🎨</h1>

            <p>
              Pick your colours, create amazing shapes,
              and make your own masterpiece!
            </p>
          </div>

          <div className="art-header-decoration">
            <span>🎨</span>
            <span>🖍️</span>
            <span>🌈</span>
          </div>
        </div>
      </header>

      <section className="art-drawing-workspace">

        {/* TOP ACTION BAR */}
        <div className="art-top-actions">

          <div className="art-history-buttons">
            <button
              type="button"
              onClick={undo}
              disabled={!canUndo}
              title="Undo"
            >
              ↶ Undo
            </button>

            <button
              type="button"
              onClick={redo}
              disabled={!canRedo}
              title="Redo"
            >
              ↷ Redo
            </button>
          </div>

          <div className="art-action-buttons">
            <button
              type="button"
              className="art-clear-button"
              onClick={() => setShowClearConfirm(true)}
            >
              🗑️ Clear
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

        {/* DRAWING CONTROLS */}
        <div className="art-controls-grid">

          <div className="art-tool-group art-tools-section">
            <span className="art-tool-title">
              🛠️ Drawing Tools
            </span>

            <div className="art-tool-options">
              {tools.map((item) => (
                <button
                  key={item.id}
                  type="button"
                  className={
                    tool === item.id ? "art-tool-active" : ""
                  }
                  onClick={() => setTool(item.id)}
                  title={item.label}
                  aria-pressed={tool === item.id}
                >
                  <span>{item.icon}</span>
                  <small>{item.label}</small>
                </button>
              ))}
            </div>
          </div>

          <div className="art-tool-group">
            <span className="art-tool-title">
              🌈 Choose Colour
            </span>

            <div className="art-color-palette">
              {colors.map((item) => (
                <button
                  key={item}
                  type="button"
                  aria-label={`Choose ${item}`}
                  title={item}
                  className={
                    `art-color-option ${
                      color === item ? "art-color-selected" : ""
                    }`
                  }
                  style={{ backgroundColor: item }}
                  onClick={() => {
                    setColor(item);
                    setTool("brush");
                  }}
                />
              ))}

              <label
                className="art-custom-color"
                title="Choose custom colour"
              >
                <span>＋</span>
                <input
                  type="color"
                  value={color}
                  aria-label="Custom colour"
                  onChange={(event) => {
                    setColor(event.target.value);
                    setTool("brush");
                  }}
                />
              </label>
            </div>
          </div>

          <div className="art-tool-group art-brush-group">
            <label htmlFor="art-brush-size">
              🖌️ Brush Size
              <strong>{brushSize}px</strong>
            </label>

            <input
              id="art-brush-size"
              type="range"
              min="1"
              max="35"
              value={brushSize}
              onChange={(event) =>
                setBrushSize(Number(event.target.value))
              }
            />

            <div className="art-brush-preview">
              <span
                style={{
                  width: `${Math.max(brushSize, 3)}px`,
                  height: `${Math.max(brushSize, 3)}px`,
                  backgroundColor: tool === "eraser" ? "#CBD5E1" : color,
                }}
              />
              <small>Brush preview</small>
            </div>
          </div>

        </div>

        {/* PAPER BACKGROUNDS */}
        <div className="art-paper-section">
          <span className="art-tool-title">
            📄 Choose Your Drawing Paper
          </span>

          <div className="art-paper-options">
            {papers.map((item) => (
              <button
                key={item.value}
                type="button"
                className={
                  paper === item.value ? "art-paper-active" : ""
                }
                onClick={() => changePaper(item.value)}
              >
                <span
                  style={{ backgroundColor: item.value }}
                />
                {item.name}
              </button>
            ))}
          </div>
        </div>

        {/* DRAWING CANVAS */}
        <div className="art-canvas-container">

          <div className="art-canvas-heading">
            <div>
              <strong>My Drawing Paper ✨</strong>
              <span>Let your imagination fly!</span>
            </div>

            <span className="art-canvas-tip">
              💡 Click and drag to draw
            </span>
          </div>

          <div
            className="art-canvas-paper"
            style={{ backgroundColor: paper }}
          >
            <canvas
              ref={canvasRef}
              className="art-drawing-canvas"
              onPointerDown={startDrawing}
              onPointerMove={draw}
              onPointerUp={stopDrawing}
              onPointerCancel={stopDrawing}
              onLostPointerCapture={() => {
                if (drawingRef.current) {
                  stopDrawing();
                }
              }}
            />
          </div>
        </div>

        <div className="art-bottom-tip">
          ⭐ Keep creating! Every picture tells a beautiful story.
        </div>

      </section>

      <footer className="art-drawing-footer">
        <span>🌈</span>
        Made with imagination and creativity!
        <span>💖</span>
      </footer>

      {/* CLEAR CONFIRMATION */}
      {showClearConfirm && (
        <div
          className="art-confirm-overlay"
          onClick={() => setShowClearConfirm(false)}
        >
          <div
            className="art-confirm-dialog"
            role="dialog"
            aria-modal="true"
            aria-labelledby="art-confirm-title"
            onClick={(event) => event.stopPropagation()}
          >
            <div className="art-confirm-icon">🎨</div>

            <h3 id="art-confirm-title">Start a New Drawing?</h3>

            <p>
              Your current drawing will be cleared.
              Make sure you have downloaded it if you want to keep it!
            </p>

            <div className="art-confirm-actions">
              <button
                type="button"
                onClick={() => setShowClearConfirm(false)}
              >
                Keep Drawing
              </button>

              <button
                type="button"
                onClick={clearCanvas}
              >
                Clear Canvas
              </button>
            </div>
          </div>
        </div>
      )}

    </main>
  );
}
