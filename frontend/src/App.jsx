import './App.css'
import { useEffect, useState } from 'react';
import axios from 'axios';
import Table from './Components/Table.jsx'
import { BrowserRouter, Routes, Route } from 'react-router-dom';
import EmployeeCreatePopup from './Components/CreateEmployee.jsx';
import { useNavigate , Outlet} from 'react-router-dom';
function Home({ employee, handleDelete }) {
    const navigate = useNavigate();

    return (
        <>
            <div className="header">
                <div className="title">
                    <h2>CDN Payroll Management System</h2>
                    <span> Complete Developer Network Internal Management</span>
                </div>
                <button
                    className="btn-primary click-effect"
                    onClick={() => navigate("/create")}
                >
                    Create Employee
                </button>
            </div>

            <div className="container">
                <Table data={employee} handleDelete={handleDelete} />
            </div>
            <Outlet />
        </>
    );

}

function App() {

    const [employee, setEmployee] = useState([]);
    useEffect(() => {
        axios.get("http://localhost:5169/api/Employee").then((response) => {
            setEmployee(response.data);
        }).catch((error) => {
            console.error("Error fetching employees:", error);
        });
    }, []); // ✅ dependency array goes here


    const handleDelete = async (id) => {
        try {
            const confirmed = window.confirm("Are you sure you want to delete this employee?");
            if (!confirmed) return;

            axios.delete(`https://localhost:5169/api/Employee/${id}`, {
                method: "DELETE"
            });

            // update UI only after DB success
            setEmployee(prev =>
                prev.filter(emp => emp.id !== id)
            );
        } catch (err) {
            console.error("Delete failed", err);
            alert("Failed to delete employee");
        }
    };

    const HandleCreate = async (e) => {
        e.preventDefault(); // stop page reload

        // Collect form data
        const formData = new FormData(e.target); // e.target is the form
        const employeeData = Object.fromEntries(formData.entries());
        // employeeData is now like:
        // { firstName: 'John', lastName: 'Doe', NationalId: '123', ... }

        try {
            // Send to API
            await axios.post("http://localhost:5169/api/Employee", employeeData);

            // Close the modal
 

            // Optional: refresh the employee table (if parent has a method)
            // await refreshEmployeeList();

        } catch (err) {
            console.error("Failed to create employee", err);
            alert("Failed to create employee");
        }
    };

   return (
    <>
           <BrowserRouter>
               <Routes>
                   <Route path="/" element={<Home employee={employee} handleDelete={handleDelete} />}>
                       <Route path="create" element={<EmployeeCreatePopup handleCreate={HandleCreate} />} />
                   </Route>
               </Routes>
           </BrowserRouter>
     </>
  )
}

export default App
