
"use client";

import { motion, AnimatePresence } from "framer-motion";
import { Palette, Sparkles, Clock3 } from "lucide-react";
import type { VisualStyle } from "./types";

interface Props {
  visualStyles: VisualStyle[];
  selectedId: number | null;
  onSelect: (id: number) => void;
  isLoading: boolean;
  questionTypeName?: string;
}

const cardVariants = {
  hidden: { opacity: 0, y: 12 },
  visible: (i: number) => ({
    opacity: 1,
    y: 0,
    transition: {
      duration: 0.3,
      delay: i * 0.055,
      ease: "easeOut" as const,
    },
  }),
};

export default function VisualStyleSection({
  visualStyles,
  selectedId,
  onSelect,
  isLoading,
  questionTypeName,
}: Props) {
  return (
    <div className="wg__section wg__visual-style-section">
      {/* Fixed heading */}
      <div className="wg__visual-style-heading">
        <div className="wg__section-head">
          <h3 className="wg__section-title">Visual Style</h3>
        </div>

        <p className="wg__section-hint">
          Choose how your worksheet looks.
        </p>
      </div>

      {/* Scrollable options area */}
      <div className="wg__visual-style-scroll">
        {isLoading && (
          <div
            className="wg__skel-grid--style"
            aria-label="Loading visual styles"
            role="status"
          >
            {[0, 1, 2, 3].map((i) => (
              <div
                key={i}
                className="wg__skeleton wg__skel-style"
              />
            ))}
          </div>
        )}

        {!isLoading && visualStyles.length === 0 && (
          <div
            className="wg__style-empty"
            role="status"
            aria-live="polite"
          >
            <div className="wg__style-empty-icon">
              <Palette size={25} aria-hidden="true" />
              <span>
                <Clock3 size={14} aria-hidden="true" />
              </span>
            </div>

            <div className="wg__style-empty-content">
              <div className="wg__style-empty-title">
                More visual styles are coming soon!
                <Sparkles size={16} aria-hidden="true" />
              </div>

              <p>
                {questionTypeName
                  ? `We're working on new visual styles for ${questionTypeName}.`
                  : "We're working on new visual styles for this question type."}
                {" "}
                For now, you can continue with the standard worksheet layout.
              </p>
            </div>
          </div>
        )}

        {!isLoading && visualStyles.length > 0 && (
          <AnimatePresence mode="wait">
            <motion.div
              className="vstyle-grid"
              initial={{ opacity: 0 }}
              animate={{ opacity: 1 }}
              exit={{ opacity: 0 }}
              transition={{ duration: 0.2 }}
            >
              {visualStyles.map((item, index) => {
                const selected =
                  selectedId === item.visualStyleId;

                return (
                  <motion.button
                    key={item.visualStyleId}
                    type="button"
                    className={`vstyle-card${
                      selected ? " vstyle-card--selected" : ""
                    }`}
                    onClick={() => onSelect(item.visualStyleId)}
                    aria-pressed={selected}
                    custom={index}
                    variants={cardVariants}
                    initial="hidden"
                    animate="visible"
                    whileHover={{
                      y: -3,
                      transition: { duration: 0.16 },
                    }}
                    whileTap={{ scale: 0.96 }}
                  >
                    <span
                      className="vstyle-card__icon"
                      aria-hidden="true"
                    >
                      {item.icon}
                    </span>

                    <span className="vstyle-card__label">
                      {item.name}
                    </span>

                    <AnimatePresence>
                      {selected && (
                        <motion.span
                          className="vstyle-card__check"
                          initial={{ scale: 0, opacity: 0 }}
                          animate={{ scale: 1, opacity: 1 }}
                          exit={{ scale: 0, opacity: 0 }}
                          transition={{
                            type: "spring",
                            stiffness: 420,
                            damping: 18,
                          }}
                          aria-hidden="true"
                        >
                          ✓
                        </motion.span>
                      )}
                    </AnimatePresence>
                  </motion.button>
                );
              })}
            </motion.div>
          </AnimatePresence>
        )}
      </div>
    </div>
  );
}
