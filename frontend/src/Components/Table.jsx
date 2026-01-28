import React from "react";
import '../css/Table.css';   // ✅ Correct import
import { BiCalculator, BiPencil, BiTrash, BiArchiveIn, BiArchiveOut } from 'react-icons/bi';
import RenderWorkingDays from "../Components/RenderWorkingDay";
import JsonSkillRenderer from "./JsonSkillRenderer";

const Table = ({ data, handleDelete}) => {
    if (!data || data.length === 0) {
        return <p className="no-data">No data available</p>;
    }

    const onEdit = (id) => {
        console.log("Edit", id);
    };
  
    const onArchive = (id) => {
        console.log("Archive", id);
    };
    const onUnarchive = (id) => {
        console.log("Unarchive", id);
    }
    return (
        <div style={{ overflowX: "auto" }}>
            <table className="premium-table">
                <thead>
                    <tr>
                        <th>Employee</th>
                        <th>Contact Info</th>
                        <th>Skills & Rate</th>
                        <th>Working Days</th>
                        <th className="text-center">Actions</th>
                    </tr>
                </thead>
                <tbody>
                    {data.map((row, idx) => (
                        <tr key={row.id || idx}>
                            {/* Column 1: Name + Employee No */}
                            <td>
                                <div className="emp-name">
                                    {row.firstName} {row.lastName}
                                </div>
                                <span className="emp-id-sub">ID: {row.employeeNo}</span>
                            </td>

                            {/* Column 2: Contact + Address */}
                            <td>
                                <div className="contact-info">{row.contactNo}</div>
                                <div className="address-sub">{row.residenceAddress}</div>
                            </td>

                            {/* Column 3: Skills + Rate */}
                            <td>
                                <div className="skill-box-container">
                                    <JsonSkillRenderer skillData={row.SkillSets} />
                                </div>
                                <div className="rate-sub">${row.dailyRate} / Day</div>
                            </td>

                            {/* Column 4: Working Days */}
                            <td>
                                <div className="schedule-flex">
                                    {RenderWorkingDays( row.workingDays)}
                                </div>
                            </td>

                            {/* Column 5: Actions */}
                            <td className="text-center actions">
                                {/* Buttons or links for edit/delete/etc */}

                                    <BiCalculator
                                        className="icon calculate Salary"
                                        title="Calculate Salary"
                                        onClick={() => onEdit(row.id)}
                                    />

                                    <BiPencil
                                        className="icon edit"
                                        title="Edit"
                                        onClick={() => onEdit(row.id)}
                                    />

                                    <BiTrash
                                        className="icon delete"
                                        title="Delete"
                                    onClick={() => handleDelete(row.id)}
                                    />

                                    {row.isArchived ? (
                                        <BiArchiveOut
                                            className="icon unarchive"
                                            title="Unarchive"
                                            onClick={() => onUnarchive(row.id)}
                                        />
                                    ) : (
                                        <BiArchiveIn
                                            className="icon archive"
                                            title="Archive"
                                            onClick={() => onArchive(row.id)}
                                        />
                                    )}
                            </td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    );
};

export default Table;