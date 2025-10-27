// src/pages/AuthCallback.tsx
import { useEffect } from "react";
import { useNavigate, useSearchParams } from "react-router-dom";
import { useDispatch } from "react-redux";
import { setToken } from "../../store/slices/authSlice";

const AuthCallback = () => {
  const [searchParams] = useSearchParams();
  const dispatch = useDispatch();
  const navigate = useNavigate();

  useEffect(() => {
    const token = searchParams.get("token");
    const role = searchParams.get("role");

    if (token && role) {
      dispatch(setToken({ token, role }));
      localStorage.setItem("token", token);
      localStorage.setItem("userRole", role);

      // Redirect to dashboard or home
      navigate("/dashboard", { replace: true });
    } else {
      // Handle error
      navigate("/login", { replace: true });
    }
  }, [searchParams, dispatch, navigate]);

  return (
    <div className="MainContainer" style={{ textAlign: "center", padding: "50px" }}>
      <p>Signing you in...</p>
    </div>
  );
};

export default AuthCallback;