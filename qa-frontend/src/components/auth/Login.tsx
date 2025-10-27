import { useState } from "react";
import { UserLoginDTO } from "../../types";
import { useLoginMutation } from "../../services/api";
import { Link, useNavigate } from "react-router-dom";
import { useDispatch } from "react-redux";
import { setToken } from "../../store/slices/authSlice";

const Login = () => {
  const [formData, setFormData] = useState<UserLoginDTO>({
    username: "",
    password: "",
  });
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);
  const [showPassword, setShowPassword] = useState(false);
  const [login] = useLoginMutation();
  const dispatch = useDispatch();
  const navigate = useNavigate();

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setFormData({
      ...formData,
      [e.target.name]: e.target.value,
    });
    if (error) setError("");
  };

  const handleSubmit = async (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    if (loading) return;

    setLoading(true);
    setError("");

    try {
      const response = await login(formData).unwrap();
      dispatch(setToken({ token: response.token, role: response.role }));

      // Show success message then redirect
      setTimeout(() => {
        navigate("/dashboard");
      }, 1000);
    } catch (err: any) {
      if (err.status === 401) {
        setError("Invalid username or password");
      } else if (err.data?.message) {
        setError(err.data.message);
      } else {
        setError("Login failed. Please try again.");
      }
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="MainContainer">
      <div className="Navbar">
        <Link to="/" className="Title">Q&A Portal</Link>
        <div className="links">
          <Link to="/questions">Questions</Link>
          <Link to="/register">Register</Link>
        </div>
      </div>

      <div className="LoginLayout">
        <div className="LeftColumn">
          <div className="LeftContent">
            <h1 className="LeftTitle">Welcome to Q&A Portal</h1>
            <p className="LeftSubtitle">
              The largest community of developers and experts sharing knowledge
            </p>

            <div className="Stats">
              <div className="StatItem">
                <div className="StatNumber">15M+</div>
                <div className="StatLabel">Questions Answered</div>
              </div>
              <div className="StatItem">
                <div className="StatNumber">2.5M+</div>
                <div className="StatLabel">Active Developers</div>
              </div>
              <div className="StatItem">
                <div className="StatNumber">98%</div>
                <div className="StatLabel">Resolution Rate</div>
              </div>
            </div>

            <div className="Features">
              <div className="FeatureItem">
                <div className="FeatureIcon"></div>
                <div>
                  <h3>Ask Questions</h3>
                  <p>Get answers in minutes</p>
                </div>
              </div>
              <div className="FeatureItem">
                <div className="FeatureIcon"></div>
                <div>
                  <h3>Share Knowledge</h3>
                  <p>Help others and build your reputation</p>
                </div>
              </div>
              <div className="FeatureItem">
                <div className="FeatureIcon"></div>
                <div>
                  <h3>Learn & Grow</h3>
                  <p>Discover solutions to complex problems</p>
                </div>
              </div>
            </div>
          </div>
        </div>

        <div className="RightColumn">
          <div className="FormCard">
            <h1>Welcome Back</h1>
            <p>
              Sign in to your account
            </p>

            {error && (
              <div className="alert alert-error" role="alert">
                <span> {error}</span>
              </div>
            )}

            <form onSubmit={handleSubmit}>
              <div className="FormGroup">
                <label htmlFor="username">Username</label>
                <input
                  type="text"
                  id="username"
                  name="username"
                  value={formData.username}
                  onChange={handleChange}
                  required
                  placeholder="Enter your username"
                  autoComplete="username"
                />
              </div>

              <div className="FormGroup">
                <label htmlFor="password">Password</label>
                <div className="PasswordField">
                  <input
                    type={showPassword ? "text" : "password"}
                    id="password"
                    name="password"
                    value={formData.password}
                    onChange={handleChange}
                    required
                    placeholder="Enter your password"
                    autoComplete="current-password"
                  />
                  <button
                    type="button"
                    className="PasswordToggle"
                    onClick={() => setShowPassword(!showPassword)}
                    aria-label={showPassword ? "Hide password" : "Show password"}
                  >
                  </button>
                </div>
              </div>

              <button
                type="submit"
                className="btn btn-primary btn-block"
                disabled={loading}
              >
                {loading ? (
                  <span>
                    Signing in...
                  </span>
                ) : "Sign In"}
              </button>

              <div className="social-login">
                <button
                  type="button"
                  className="btn btn-google"
                  onClick={() => {
                    window.location.href = "http://localhost:5085/api/auth/google-login";
                  }}
                  disabled={loading}
                >
                  Sign in with Google
                </button>
              </div>
            </form>

            <div className="last-block">
              <br />
              <p>
                Don't have an account?{" "}
                <Link to="/register">
                  Create one
                </Link>
              </p>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default Login;