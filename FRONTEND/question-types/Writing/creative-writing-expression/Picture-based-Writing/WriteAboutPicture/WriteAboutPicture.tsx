"use client";

import "@/styles/worksheet.css";

export default function WriteAboutPicture({ data }: { data: any }) {
    const items = data?.items ?? [];

    return (
        <div className="wap-container">
            <h2 className="wap-title">Write About the Picture</h2>

            <p className="wap-instruction">
                Look at each picture and write about what is happening.
            </p>

            <div className="wap-grid">
                {items.map((item: any, index: number) => (
                    <div className="wap-card" key={index}>
                        <div className="wap-number">{index + 1}.</div>

                        <div className="wap-picture">
                            {item.picture}
                        </div>

                        {item.showGuide && item.guide?.length > 0 && (
                            <div className="wap-guide">
                                {item.guide.map((detail: string, i: number) => (
                                    <span className="wap-guide-item" key={i}>
                                        {detail}
                                    </span>
                                ))}
                            </div>
                        )}

                        <div className="wap-lines">
                            {Array.from({
                                length: item.writingLines ?? 3
                            }).map((_, i) => (
                                <div className="wap-line" key={i} />
                            ))}
                        </div>
                    </div>
                ))}
            </div>
        </div>
    );
}