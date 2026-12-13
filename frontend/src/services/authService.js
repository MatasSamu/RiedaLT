import { API_URL } from "./api";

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

export function setCurrentUser(user) {
  currentUser = user;
}

async function adminUsersRequest(path = "", options = {}) {
  const response = await fetch(`${API_URL}/admin/users${path}`, {
    ...options,
    credentials: "include",
    headers: {
      "Content-Type": "application/json",
      ...options.headers,
    },
  });
  const data = response.status === 204
    ? null
    : await response.json().catch(() => null);

  if (!response.ok) {
    throw new Error(
      data?.message || data?.detail || `API klaida: ${response.status}`,
    );
  }

  return data;
}

export function getAdminUsers() {
  return adminUsersRequest();
}

export function updateAdminEmployeeRole(employeeId, role) {
  return adminUsersRequest(
    `/employees/${encodeURIComponent(employeeId)}/role`,
    {
      method: "PUT",
      body: JSON.stringify({ role }),
    },
  );
}

export async function logoutUser() {
  await authRequest("logout", {
    method: "POST",
  });

  currentUser = null;
}