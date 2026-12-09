
"use client";

import { useState } from "react";
import { motion, AnimatePresence } from "framer-motion";
import { ListOrdered, Sparkles, Clock3 } from "lucide-react";

import type { QuestionCountOption } from "./types";

interface Props {
  questionCount: QuestionCountOption[];
  selectedId: number | null;
  onSelect: (id: number) => void;
  isLoading?: boolean;
}

const cardVariants = {
  hidden: { opacity: 0, scale: 0.88 },
  visible: (i: number) => ({
    opacity: 1,
    scale: 1,
    transition: {
      duration: 0.28,
      delay: i * 0.05,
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

export default function QuestionCountSection({
  questionCount,
  selectedId,
  onSelect,
  isLoading = false,
}: Props) {
  const [open, setOpen] = useState(true);
  const isUnavailable =
    !isLoading && questionCount.length === 0;
  const selectedItem = questionCount.find(
    (item) => item.questionCountOptionId === selectedId,
  );

  return (
    <div className="wg__section wg__question-count-section">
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
        aria-controls="wg-count-panel"
      >
        <span className="wg__acc-left">
          <span className="wg__section-title">
            Number of Questions
          </span>
          {selectedItem && (
            <span className="wg__acc-value">
              {selectedItem.questionCount}{" "}
              {/* {selectedItem.questionCount === 1 ? "question" : "questions"} */}
            </span>
          )}
        </span>

        <span
          className={`wg__acc-chevron${open ? " wg__acc-chevron--open" : ""}`}
          aria-hidden="true"
        >
          ▾
        </span>
      </div>

      {/* Collapsible question count content */}
      <AnimatePresence initial={false}>
        {open && (
          <motion.div
            id="wg-count-panel"
            className="wg__acc-body"
            variants={collapseVariants}
            initial="closed"
            animate="open"
            exit="closed"
          >
            {/* <p className="wg__section-hint">
              How much practice do you need?
            </p> */}

            <div className="wg__count-content">
              {/* Loading state */}
              {isLoading && (
                <div
                  className="wg__skel-row"
                  aria-label="Loading question counts"
                  role="status"
                >
                  {[0, 1, 2, 3].map((i) => (
                    <div
                      key={i}
                      className="wg__skeleton wg__skel-count"
                    />
                  ))}
                </div>
              )}

              {/* No question counts available */}
              {isUnavailable && (
                <div
                  className="wg__count-empty"
                  role="status"
                  aria-live="polite"
                >
                  <div className="wg__count-empty-icon">
                    <ListOrdered size={25} aria-hidden="true" />

                    <span>
                      <Clock3 size={14} aria-hidden="true" />
                    </span>
                  </div>

                  <div className="wg__count-empty-content">
                    <h4 className="wg__count-empty-title">
                      More practice options coming soon!
                      <Sparkles size={17} aria-hidden="true" />
                    </h4>

                    <p>
                      Question-count options aren&apos;t available for this
                      selection yet. We&apos;re working on adding more
                      practice choices.
                    </p>
                  </div>
                </div>
              )}

              {/* Available question-count options */}
              {!isLoading && questionCount.length > 0 && (
                <AnimatePresence mode="wait">
                  <motion.div
                    className="count-grid"
                    initial={{ opacity: 0 }}
                    animate={{ opacity: 1 }}
                    exit={{ opacity: 0 }}
                    transition={{ duration: 0.2 }}
                  >
                    {questionCount.map((item, index) => {
                      const selected =
                        selectedId === item.questionCountOptionId;

                      return (
                        <motion.button
                          key={item.questionCountOptionId}
                          type="button"
                          className={[
                            "count-card",
                            selected ? "count-card--selected" : "",
                          ]
                            .filter(Boolean)
                            .join(" ")}
                          onClick={() =>
                            onSelect(item.questionCountOptionId)
                          }
                          aria-pressed={selected}
                          custom={index}
                          variants={cardVariants}
                          initial="hidden"
                          animate="visible"
                          whileHover={{
                            y: -1,
                            transition: { duration: 0.14 },
                          }}
                          whileTap={{ scale: 0.97 }}
                        >
                          <span className="count-card__num">
                            {item.questionCount}
                          </span>

                          <span className="count-card__label">
                            {item.questionCount === 1
                              ? "question"
                              : "questions"}
                          </span>

                          <AnimatePresence>
                            {selected && (
                              <motion.span
                                className="count-card__check"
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
          </motion.div>
        )}
      </AnimatePresence>
    </div>
  );
}
