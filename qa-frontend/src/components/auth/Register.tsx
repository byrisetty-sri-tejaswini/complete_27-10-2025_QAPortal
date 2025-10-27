import { useState } from "react";
import { UserCreateDTO } from "../../types";
import { useRegisterMutation, useLoginMutation } from "../../services/api";
import { Link, useNavigate } from "react-router-dom";
import { useDispatch } from "react-redux";
import { setToken } from "../../store/slices/authSlice";

const Register = () => {
  const [formData, setFormData] = useState<UserCreateDTO>({
    username: "",
    email: "",
    password: "",
    role: "User", // Default role
  });
  const [error, setError] = useState("");
  const [success, setSuccess] = useState(false);
  const [loading, setLoading] = useState(false);
  const [showPassword, setShowPassword] = useState(false);
  const [register] = useRegisterMutation();
  const [login] = useLoginMutation();
  const navigate = useNavigate();
  const dispatch = useDispatch();

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setFormData({
      ...formData,
      [e.target.name]: e.target.value,
    });
    if (error) setError("");
  };

  const handleSubmit = async (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    setLoading(true);
    setError("");

    try {
      // Register user
      await register(formData).unwrap();

      // Auto-login after registration
      const loginResponse = await login({
        username: formData.username,
        password: formData.password,
      }).unwrap();

      dispatch(setToken({ token: loginResponse.token, role: loginResponse.role }));
      setSuccess(true);

      setTimeout(() => {
        navigate("/dashboard");
      }, 1500);
    } catch (err: any) {
      setError(
        err.data?.message ||
        "Registration failed. Please try again."
      );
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
          <Link to="/login">Login</Link>
        </div>
      </div>
      <div className="RegisterLayout">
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
            <h1>Create Account</h1>
            <p>
              Join our community of knowledge seekers
            </p>

            {error && (
              <div className="alert alert-error" role="alert">
                <span> {error}</span>
              </div>
            )}

            {success && (
              <div className="alert alert-success" role="alert">
                <span>Registration successful! Redirecting...</span>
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
                  placeholder="Choose a username"
                  minLength={3}
                />
              </div>

              <div className="FormGroup">
                <label htmlFor="email">Email</label>
                <input
                  type="email"
                  id="email"
                  name="email"
                  value={formData.email}
                  onChange={handleChange}
                  required
                  placeholder="your@email.com"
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
                    placeholder="Create a password"
                    minLength={6}
                  />
                  <button
                    type="button"
                    className="PasswordToggle"
                    onClick={() => setShowPassword(!showPassword)}
                    aria-label={showPassword ? "Hide password" : "Show password"}
                  >
                    {showPassword ? "Hide" : "Show"}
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
                    Creating account...
                  </span>
                ) : "Create Account"}
              </button>
            </form>

            <div>
              <br />
              <p className="last-block">
                Already have an account?{" "}
                <Link to="/login">
                  Sign in
                </Link>
              </p>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default Register;