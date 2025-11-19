import { Suspense } from "react";
import Login from "./pages/auth/Login";
import "./styles/index.scss";
import { createBrowserRouter, RouterProvider } from "react-router-dom";
import Root from "./Root";
import ErrorPage from "./shared/ErrorPage";
import Register from "./pages/auth/Register";
import Home from "./pages/home/Home";
import Images from "./pages/images/Images";
import { AuthProvider } from "./pages/hooks/auth/AuthProvider";
import { FolderImages } from "./pages/folderImages/FolderImages";
import Packets from "./pages/packets/Packets";

const router = createBrowserRouter([
  {
    path: "/",
    element: <Root />,
    errorElement: <ErrorPage />,
    children: [
      {
        path:"/",
        element:<Home/>,
        errorElement:<ErrorPage/>
      },
      {
        path:"/packets",
        element: <Packets/>,
        errorElement: <ErrorPage/>
      },
      {
        path: "/login",
        element: (
          <Suspense fallback={<div>loading...</div>}>
            <Login />
          </Suspense>
        ),
      },
      {
        path: "/register",
        element: (
          <Suspense fallback={<div>loading...</div>}>
            <Register />
          </Suspense>
        ),
      },
      {
        path: "/images",
        element: (
          <Suspense fallback={<div>loading...</div>}>
            <Images />
          </Suspense>
        ),
      },
      {
        path:"/folder/:id",
        element: (
          <Suspense fallback={<div>loading...</div>}>
            <FolderImages/>
          </Suspense>
        )
      }
    ],
  },
]);

function App() {
  return <>
    <AuthProvider>
      <RouterProvider router={router} />;
    </AuthProvider>
  </>
}

export default App;
