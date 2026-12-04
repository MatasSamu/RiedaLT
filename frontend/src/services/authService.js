import { API_URL } from "./api";
import { initialUsers } from "../data/mockReservations";

const USERS_KEY = "riedalt-users";

let currentUser = null;

async function authRequest(endpoint, options = {}) {
  const response = await fetch(`${API_URL}/auth/${endpoint}`, {
    ...options,
    credentials: "include",
    headers: {
      "Content-Type": "application/json",
      ...options.headers,
    },
  });

  if (!response.ok) {
    const data = await response.json().catch(() => null);
    const validationMessage = data?.errors
      ? Object.values(data.errors).flat()[0]
      : null;

    throw new Error(
      data?.message ||
        validationMessage ||
        data?.detail ||
        `API klaida: ${response.status}`
    );
  }

  return await response.json();
}

export async function loginUser(email, password) {
  if (!email.trim() || !password) {
    throw new Error("Įveskite el. paštą ir slaptažodį.");
  }

  const user = await authRequest("login", {
    method: "POST",
    body: JSON.stringify({
      email: email.trim(),
      password,
    }),
  });

  currentUser = user;

  return user;
}

export function registerUser({
  firstName,
  lastName,
  email,
  phone,
  birthDate,
  password,
}) {
  return authRequest("register", {
    method: "POST",
    body: JSON.stringify({
      firstName: firstName.trim(),
      lastName: lastName.trim(),
      email: email.trim(),
      phone: phone.trim(),
      birthDate,
      password,
    }),
  });
}

export async function restoreSession() {
  const response = await fetch(`${API_URL}/auth/me`, {
    credentials: "include",
  });

  if (response.status === 401) {
    currentUser = null;
    return null;
  }

  if (!response.ok) {
    throw new Error("Nepavyko patikrinti prisijungimo sesijos.");
  }

  currentUser = await response.json();

  return currentUser;
}

export function getCurrentUser() {
  return currentUser;
}

export async function logoutUser() {
  await authRequest("logout", {
    method: "POST",
  });

  currentUser = null;
}

// Laikinas suderinamumas su administratoriaus funkcionalumu

export function getUsers() {
  const storedUsers = localStorage.getItem(USERS_KEY);

  return storedUsers
    ? JSON.parse(storedUsers)
    : initialUsers;
}

export function updateUserRole(userId, newRole) {
  if (currentUser?.role !== "admin") {
    throw new Error(
      "Tik administratorius gali keisti naudotojų roles."
    );
  }

  const allowedRoles = ["customer", "employee", "admin"];

  if (!allowedRoles.includes(newRole)) {
    throw new Error("Neteisinga naudotojo rolė.");
  }

  const users = getUsers();

  if (!users.some(
    user => String(user.id) === String(userId)
  )) {
    throw new Error("Naudotojas nerastas.");
  }

  const updatedUsers = users.map(user =>
    String(user.id) === String(userId)
      ? { ...user, role: newRole }
      : user
  );

  localStorage.setItem(
    USERS_KEY,
    JSON.stringify(updatedUsers)
  );

  return updatedUsers;
}