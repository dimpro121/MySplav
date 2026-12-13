import React, { Fragment } from 'react';
import "./RoutePreview.css";

export default function RoutePreview({ handlePreviewChange, isLoading, previewImg }) {
    return (
        <Fragment>
            <div className="mb-3">
                <label htmlFor="preview" className="form-label">
                    Превью маршрута
                </label>
                {previewImg && (
                    <img
                        className="RoutePreview-image mb-2"
                        src={`/imgs/routes/${previewImg}`}
                        alt="Превью маршрута"
                    />
                )}
                <input
                    type="file"
                    className="form-control"
                    id="preview"
                    accept=".jpg,.jpeg,.png,.webp,.gif"
                    onChange={(e) => handlePreviewChange(e.target.files[0])}
                    disabled={isLoading}
                />
            </div>
        </Fragment>
    );
}
