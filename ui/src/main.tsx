import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
import "./index.css";
import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { RouterProvider } from "react-router-dom";
import { TimerProvider } from "./components/TimerProvider";
import { UIProvider } from "./components/UIProvider";
import router from "./router";
import { setSessionExpiredHandler } from "./services/api";

const rootElement = document.getElementById("root");
if (!rootElement) throw new Error("Root element #root was not found");

const queryClient = new QueryClient({
  defaultOptions: { queries: { retry: 1, refetchOnWindowFocus: false } },
});

setSessionExpiredHandler(() => queryClient.setQueryData(["me"], null));

createRoot(rootElement).render(
  <StrictMode>
    <QueryClientProvider client={queryClient}>
      <UIProvider>
        <TimerProvider>
          <RouterProvider router={router} />
        </TimerProvider>
      </UIProvider>
    </QueryClientProvider>
  </StrictMode>
);
