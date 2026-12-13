import { apiRequest } from "./api";

// Paskyros valdiklis (API: /api/account)

function accountPath(userType, id) {
  return `/account/${encodeURIComponent(userType)}/${encodeURIComponent(id)}`;
}

export function getOwnAccount() {
  return apiRequest("/account");
}

export function getAccount(userType, id) {
  return apiRequest(accountPath(userType, id));
}

export function updateAccount(userType, id, form) {
  return apiRequest(accountPath(userType, id), {
    method: "PUT",
    body: JSON.stringify({
      firstName: form.firstName,
      lastName: form.lastName,
      email: form.email,
      phone: form.phone,
      birthDate: userType === "customer" && form.birthDate
        ? form.birthDate
        : null,
      newPassword: form.newPassword || null,
    }),
  });
}

export function deleteAccount(userType, id) {
  return apiRequest(accountPath(userType, id), { method: "DELETE" });
}
