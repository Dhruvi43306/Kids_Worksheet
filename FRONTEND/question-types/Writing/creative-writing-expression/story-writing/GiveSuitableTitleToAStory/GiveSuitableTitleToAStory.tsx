"use client";

import "@/styles/worksheet.css";

export default function GiveSuitableTitleToAStory({
    data
}: {
    data: any;
}) {
    const items = data?.items ?? [];

    return (
        <div className="gstats-container">
            <h2 className="gstats-title">Give a Suitable Title</h2>

            <p className="gstats-instruction">
                Read each story carefully and write a suitable title.
            </p>

            <div className="gstats-list">
                {items.map((item: any, index: number) => (
                    <div className="gstats-card" key={index}>
                        <div className="gstats-number">
                            Story {index + 1}
                        </div>

                        <div className="gstats-story">
                            {item.storyText}
                        </div>

                        <div className="gstats-answer">
                            <span className="gstats-label">
                                My title:
                            </span>

                            <div className="gstats-title-line" />
                        </div>

                        {Array.from({
                            length: Math.max(
                                0,
                                (item.writingLines ?? 2) - 1
                            )
                        }).map((_, i) => (
                            <div
                                className="gstats-extra-line"
                                key={i}
                            />
                        ))}
                    </div>
                ))}
            </div>
        </div>
    );
}