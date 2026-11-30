"use client";

import "@/styles/worksheet.css";

export default function WriteTheNameOfThePic({ data }: { data: any }) {
    const items = data?.items ?? [];

    return (
        <div className="wtnp-container">
            <h2 className="wtnp-title">Write the Name of the Picture</h2>
            <p className="wtnp-instruction">
                Look at each picture and write its name.
            </p>

            <div className="wtnp-grid">
                {items.map((item: any, index: number) => (
                    <div className="wtnp-card" key={index}>
                        <div className="wtnp-number">{index + 1}</div>

                        <div className="wtnp-picture">
                            {item.picture}
                        </div>

                        {item.showGuide && (
                            <div className="wtnp-guide">
                                {item.word}
                            </div>
                        )}

                        <div className="wtnp-lines">
                            {Array.from({
                                length: item.writingLines ?? 2
                            }).map((_, i) => (
                                <div className="wtnp-line" key={i} />
                            ))}
                        </div>
                    </div>
                ))}
            </div>
        </div>
    );
}