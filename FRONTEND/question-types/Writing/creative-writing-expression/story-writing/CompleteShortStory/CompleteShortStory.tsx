"use client";

import "@/styles/worksheet.css";

export default function CompleteShortStory({ data }: { data: any }) {
    const items = data?.items ?? [];

    return (
        <div className="css-container">
            <h2 className="css-title">Complete the Short Story</h2>

            <p className="css-instruction">
                Read each story and complete the missing part.
            </p>

            <div className="css-grid">
                {items.map((item: any, index: number) => (
                    <div className="css-card" key={index}>
                        <div className="css-number">{index + 1}.</div>

                        {item.storyTitle && (
                            <h3 className="css-story-title">
                                {item.storyTitle}
                            </h3>
                        )}

                        <div className="css-story">
                            {item.storyText}
                        </div>

                        {item.showGuide && item.storyHints?.length > 0 && (
                            <div className="css-hints">
                                <div className="css-hints-title">
                                    Helpful clues
                                </div>

                                <div className="css-hints-list">
                                    {item.storyHints.map(
                                        (hint: string, i: number) => (
                                            <span
                                                className="css-hint"
                                                key={i}
                                            >
                                                {hint}
                                            </span>
                                        )
                                    )}
                                </div>
                            </div>
                        )}

                        <div className="css-lines">
                            {Array.from({
                                length: item.writingLines ?? 4
                            }).map((_, i) => (
                                <div className="css-line" key={i} />
                            ))}
                        </div>
                    </div>
                ))}
            </div>
        </div>
    );
}