
"use client";

import { useState } from "react";
import type { CSSProperties } from "react";
import { motion, AnimatePresence } from "framer-motion";
import { Sparkles, Clock3, Gauge } from "lucide-react";

import type { Difficulty } from "./types";

interface DifficultyUI {
  icon: string;
  color: string;
}

interface Props {
  difficulty: Difficulty[];
  selectedId: number | null;
  loading: boolean;
  ui: DifficultyUI[];
  onSelect: (id: number) => void;
}

const cardVariants = {
  hidden: { opacity: 0, y: 12 },
  visible: (i: number) => ({
    opacity: 1,
    y: 0,
    transition: {
      duration: 0.32,
      delay: i * 0.06,
      ease: "easeOut" as const,
    },
  }),
};

const collapseVariants = {
  open: {
    height: "auto",
    opacity: 1,
    transition: {
      duration: 0.22,
      ease: "easeOut" as const,
    },
  },
  closed: {
    height: 0,
    opacity: 0,
    transition: {
      duration: 0.18,
      ease: "easeIn" as const,
    },
  },
};

export default function DifficultySection({
  difficulty,
  selectedId,
  loading,
  ui,
  onSelect,
}: Props) {
  const [open, setOpen] = useState(true);
  const selectedItem = difficulty.find((d) => d.difficultyId === selectedId);

  return (
    <div className="wg__section wg__difficulty-section">
      {/* Clickable fixed heading */}
      <div
        role="button"
        tabIndex={0}
        className="wg__acc-trigger"
        onClick={() => setOpen((prev) => !prev)}
        onKeyDown={(e) => {
          if (e.key === "Enter" || e.key === " ") {
            e.preventDefault();
            setOpen((prev) => !prev);
          }
        }}
        aria-expanded={open}
        aria-controls="wg-difficulty-panel"
      >
        <span className="wg__acc-left">
          <span className="wg__section-title">Difficulty</span>
          {selectedItem && (
            <span className="wg__acc-value">{selectedItem.name}</span>
          )}
        </span>

        <span
          className={`wg__acc-chevron${open ? " wg__acc-chevron--open" : ""}`}
          aria-hidden="true"
        >
          ▾
        </span>
      </div>

      {/* Collapsible difficulty content */}
      <AnimatePresence initial={false}>
        {open && (
          <motion.div
            id="wg-difficulty-panel"
            className="wg__acc-body"
            variants={collapseVariants}
            initial="closed"
            animate="open"
            exit="closed"
          >
            {/* <p className="wg__section-hint">
              Choose the level that feels right.
            </p> */}

            <div className="wg__difficulty-content">
              {/* Loading state */}
              {loading && (
                <div
                  className="wg__skel-grid--diff"
                  aria-label="Loading difficulty options"
                  role="status"
                >
                  {[0, 1, 2, 3].map((i) => (
                    <div
                      key={i}
                      className="wg__skeleton wg__skel-diff"
                    />
                  ))}
                </div>
              )}

              {/* Empty state */}
              {!loading && difficulty.length === 0 && (
                <div
                  className="wg__difficulty-empty"
                  role="status"
                  aria-live="polite"
                >
                  <div className="wg__difficulty-empty-icon">
                    <Gauge size={25} aria-hidden="true" />

                    <span>
                      <Clock3 size={14} aria-hidden="true" />
                    </span>
                  </div>

                  <div className="wg__difficulty-empty-content">
                    <h4 className="wg__difficulty-empty-title">
                      More difficulty levels coming soon!
                      <Sparkles size={17} aria-hidden="true" />
                    </h4>

                    <p>
                      Difficulty options aren&apos;t available for this
                      selection yet. We&apos;re working on adding more
                      ways to practise and learn.
                    </p>
                  </div>
                </div>
              )}

              {/* Available difficulty options */}
              {!loading && difficulty.length > 0 && (
                <AnimatePresence mode="wait">
                  <motion.div
                    className="diff-grid"
                    initial={{ opacity: 0 }}
                    animate={{ opacity: 1 }}
                    exit={{ opacity: 0 }}
                    transition={{ duration: 0.2 }}
                  >
                    {difficulty.map((item, index) => {
                      const selected =
                        selectedId === item.difficultyId;

                      const currentUI =
                        ui.length > 0
                          ? ui[index % ui.length]
                          : undefined;

                      return (
                        <motion.button
                          key={item.difficultyId}
                          type="button"
                          className={[
                            "diff-card",
                            selected ? "diff-card--selected" : "",
                          ]
                            .filter(Boolean)
                            .join(" ")}
                          style={
                            {
                              "--opt-color": currentUI?.color ?? "#6366f1",
                            } as CSSProperties
                          }
                          onClick={() =>
                            onSelect(item.difficultyId)
                          }
                          aria-pressed={selected}
                          custom={index}
                          variants={cardVariants}
                          initial="hidden"
                          animate="visible"
                          whileHover={{
                            x: 2,
                            transition: { duration: 0.14 },
                          }}
                          whileTap={{ scale: 0.98 }}
                        >
                          <span
                            className="diff-card__icon"
                            aria-hidden="true"
                          >
                            {currentUI?.icon ?? "⭐"}
                          </span>

                          <span className="diff-card__label">
                            {item.name}
                          </span>

                          <AnimatePresence>
                            {selected && (
                              <motion.span
                                className="diff-card__check"
                                initial={{
                                  scale: 0,
                                  opacity: 0,
                                }}
                                animate={{
                                  scale: 1,
                                  opacity: 1,
                                }}
                                exit={{
                                  scale: 0,
                                  opacity: 0,
                                }}
                                transition={{
                                  type: "spring",
                                  stiffness: 400,
                                  damping: 18,
                                }}
                                aria-hidden="true"
                              >
                                ✓
                              </motion.span>
                            )}
                          </AnimatePresence>

                          <span
                            className="diff-card__stripe"
                            aria-hidden="true"
                          />
                        </motion.button>
                      );
                    })}
                  </motion.div>
                </AnimatePresence>
              )}
            </div>
          </motion.div>
        )}
      </AnimatePresence>
    </div>
  );
}
