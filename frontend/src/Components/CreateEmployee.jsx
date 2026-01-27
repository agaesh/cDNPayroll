import React from "react";
import { useNavigate } from "react-router-dom";
import '../css/EmployeeCreatePopup.css';

const EmployeeCreatePopup = ({ HandleCreate }) => {
    const navigate = useNavigate();

    const handleClose = () => {
        navigate(-1); // go back to previous page
    };

    return (
        <div className="modal-overlay">
            <div className="modal-content">
                <h2>Create Employee</h2>
                <form className="form-grid" onSubmit={HandleCreate}>
                    {/* Basic Info */}
                    <input type="text" name="firstName" placeholder="First Name" required />
                    <input type="text" name="lastName" placeholder="Last Name" required />

                    {/* National ID + Contact No */}
                    <input type="text" name="NationalId" placeholder="National ID" required />
                    <input type="text" name="contactNo" placeholder="Contact Number" required />

                    {/* Residence Address (full row) */}
                    <input type="text" name="residenceAddress" placeholder="Residence Address" className="full-width" required />

                    {/* Skill Sets (full row) */}
                    <input type="text" name="skillSets" placeholder="Skill Sets (comma separated)" className="full-width" />

                    {/* Working Days + DOB side by side */}
                    <input
                        type="number"
                        name="workingDays"
                        placeholder="Working Days (1–7)"
                        min="1"
                        max="7"
                        required
                    />
                    <input type="date" name="dob" placeholder="Date of Birth" required />

                    {/* Buttons */}
                    <div className="button-group full-width">
                        <button type="submit">Create</button>
                        <button type="button" onClick={handleClose}>Close</button>
                    </div>
                </form>
            </div>
        </div>
    );
};

export default EmployeeCreatePopup;
