import './App.css'
import { useEffect, useState } from 'react';
import axios from 'axios';
import Table from './Components/Table.jsx'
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

   return (
    <>
      <div className="header">
         <div className="title">
            <h2>CDN Payroll Management System</h2>
                 <span> Complete Developer Network Internal Management</span>
         </div>
               <button className="btn-primary click-effect">Create Employee</button>
          </div>

           <div className="container">
               <Table data={employee} handleDelete={handleDelete} />
          </div>
      </>
  )
}

export default App
