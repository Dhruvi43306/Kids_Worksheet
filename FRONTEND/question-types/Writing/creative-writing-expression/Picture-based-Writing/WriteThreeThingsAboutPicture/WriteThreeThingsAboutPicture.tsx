"use client";

import "@/styles/worksheet.css";

export default function WriteThreeThingsAboutPicture({
    data
}: {
    data: any;
}) {
    const items = data?.items ?? [];

    return (
        <div className="wttap-container">
            <h2 className="wttap-title">
                Write Three Things About the Picture
            </h2>

            <p className="wttap-instruction">
                Look at each picture and write three things you notice.
            </p>

            <div className="wttap-grid">
                {items.map((item: any, index: number) => (
                    <div className="wttap-card" key={index}>
                        <div className="wttap-number">{index + 1}.</div>

                        <div className="wttap-picture">
                            {item.picture}
                        </div>

                        {item.showGuide && item.prompts?.length > 0 && (
                            <div className="wttap-prompts">
                                {item.prompts.map(
                                    (prompt: string, i: number) => (
                                        <div className="wttap-prompt" key={i}>
                                            <span className="wttap-prompt-number">
                                                {i + 1}.
                                            </span>
                                            {prompt}
                                        </div>
                                    )
                                )}
                            </div>
                        )}

                        <div className="wttap-answer-list">
                            {Array.from({ length: 3 }).map((_, i) => (
                                <div className="wttap-answer" key={i}>
                                    <span className="wttap-answer-number">
                                        {i + 1}.
                                    </span>

                                    <div className="wttap-line" />
                                </div>
                            ))}
                        </div>
                    </div>
                ))}
            </div>
        </div>
    );
}