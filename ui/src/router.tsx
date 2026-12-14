import { createBrowserRouter } from "react-router-dom";
import RegisterView from "./views/Register/RegisterView";
import MainView from "./views/MainView";
import LoginView from "./views/Login/LoginView";

const router = createBrowserRouter(
  [
    { path: "/", element: <MainView /> },
    { path: "/login", element: <LoginView /> },
    { path: "/register", element: <RegisterView /> },
  ],
  { basename: import.meta.env.BASE_URL }
);

export default router;
