
import { useEffect, useState } from "react";
import {
  getAdminUsers,
  getCurrentUser,
  updateAdminEmployeeRole,
} from "../../services/authService";
import "./AdminUsers.css";

function AdminUsers() {
  const [users, setUsers] = useState([]);
  const [message, setMessage] = useState("");
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(true);
  const [updatingEmployeeId, setUpdatingEmployeeId] = useState(null);

  const currentUser = getCurrentUser();

  useEffect(() => {
    let active = true;

    getAdminUsers()
      .then((data) => {
        if (active) setUsers(data);
      })
      .catch((requestError) => {
        if (active) setError(requestError.message);
      })
      .finally(() => {
        if (active) setLoading(false);
      });

    return () => {
      active = false;
    };
  }, []);

  async function handleRoleChange(employeeId, newRole) {
    setMessage("");
    setError("");
    setUpdatingEmployeeId(employeeId);

    try {
      await updateAdminEmployeeRole(employeeId, newRole);
      setUsers((currentUsers) =>
        currentUsers.map((user) =>
          user.userType === "employee" && user.id === employeeId
            ? { ...user, role: newRole }
            : user,
        ),
      );
      setMessage("Naudotojo rolė sėkmingai pakeista.");
    } catch (err) {
      setError(err.message);
    } finally {
      setUpdatingEmployeeId(null);
    }
  }

  function getRoleName(role) {
    if (role === "admin") return "Administratorius";
    if (role === "employee") return "Darbuotojas";
    return "Klientas";
  }

  return (
    <main className="page-container admin-users-page">
      <section className="page-heading">
        <p className="home-subtitle">ADMINISTRAVIMAS</p>
        <h1>Naudotojų sąrašas</h1>
        <p className="page-description">
          Peržiūrėkite registruotus naudotojus ir keiskite darbuotojų roles.
        </p>
      </section>

      <section className="admin-users-content">
        <div className="admin-users-heading">
          <div>
            <p className="home-subtitle">NAUDOTOJŲ VALDYMAS</p>
            <h2>Visi naudotojai</h2>
          </div>

          <span className="admin-users-count">
            Iš viso: {users.length}
          </span>
        </div>

        {message && (
          <p className="admin-users-success">{message}</p>
        )}

        {error && (
          <p className="admin-users-error">{error}</p>
        )}

        <div className="admin-users-table-wrapper">
          <table className="admin-users-table">
            <thead>
              <tr>
                <th>Naudotojas</th>
                <th>El. paštas</th>
                <th>Dabartinė rolė</th>
                <th>Darbuotojo rolė</th>
              </tr>
            </thead>

            <tbody>
              {users.map((user) => {
                const isSelf =
                  user.userType === "employee" &&
                  String(currentUser?.id) === String(user.id);

                return (
                  <tr key={`${user.userType}-${user.id}`}>
                    <td>
                      <div className="admin-user-info">
                        <span className="admin-user-avatar">
                          {(user.firstName || "N")
                            .charAt(0)
                            .toUpperCase()}
                        </span>

                        <strong>
                          {[user.firstName, user.lastName]
                            .filter(Boolean)
                            .join(" ") || "Naudotojas"}
                        </strong>
                      </div>
                    </td>

                    <td>{user.email}</td>

                    <td>
                      <span
                        className={`admin-role admin-role-${user.role || "customer"}`}
                      >
                        {getRoleName(user.role)}
                      </span>
                    </td>

                    <td>
                      {user.userType === "customer" ? (
                        <span className="admin-user-self">
                          Kliento rolė
                        </span>
                      ) : (
                        <>
                          <select
                            value={user.role}
                            onChange={(e) =>
                              handleRoleChange(user.id, e.target.value)
                            }
                            disabled={isSelf || updatingEmployeeId !== null}
                            aria-label={`Keisti ${user.firstName || "darbuotojo"} rolę`}
                          >
                            <option value="employee">Darbuotojas</option>
                            <option value="admin">Administratorius</option>
                          </select>

                          {isSelf && (
                            <span className="admin-user-self">
                              Jūsų paskyra
                            </span>
                          )}
                        </>
                      )}
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>

          {loading && (
            <div className="admin-users-empty">Kraunami naudotojai...</div>
          )}

          {!loading && !error && users.length === 0 && (
            <div className="admin-users-empty">
              Naudotojų dar nėra.
            </div>
          )}
        </div>
      </section>
    </main>
  );
}

export default AdminUsers;
